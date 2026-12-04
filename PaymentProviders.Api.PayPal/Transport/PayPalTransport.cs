using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Refit;

namespace PaymentProviders.Api.PayPal.Transport;

internal sealed partial class PayPalTransport
{
	internal const string DebugIdHeader = "PayPal-Debug-Id";

	internal static readonly JsonSerializerSettings JsonSettings = new()
	{
		NullValueHandling = NullValueHandling.Ignore,
		DateParseHandling = DateParseHandling.None
	};

	private readonly PayPalApiSettings _settings;

	private readonly HttpClient _http;

	public PayPalTransport(PayPalApiSettings settings, HttpClient http)
	{
		_settings = settings;
		_http = http;
		CreateApis(http, new RefitSettings { ContentSerializer = new NewtonsoftJsonContentSerializer(JsonSettings) });
	}

	public IDictionary<string, string> Headers(PayPalRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();

		void Add(string name, string? value)
		{
			if (!string.IsNullOrEmpty(value))
				headers[name] = value!;
		}

		Add("PayPal-Partner-Attribution-Id", requestOptions?.PartnerAttributionId ?? _settings.PartnerAttributionId);
		Add("PayPal-Request-Id", requestOptions?.RequestId);
		Add("PayPal-Auth-Assertion", requestOptions?.AuthAssertion);
		Add("PayPal-Mock-Response", requestOptions?.MockResponse);
		Add("Prefer", requestOptions?.Prefer);
		Add("PayPal-Client-Metadata-Id", requestOptions?.ClientMetadataId);
		if (requestOptions?.EnforceIso8601Format != null)
			Add("PayPal-Enforce-ISO8601-Format", requestOptions.EnforceIso8601Format.Value ? "true" : "false");
		if (!string.IsNullOrEmpty(requestOptions?.AccessToken))
			Add("Authorization", "Bearer " + requestOptions!.AccessToken);

		return headers;
	}

	/// <summary>The authorization of a call signed with the client ID and secret instead of an access token.</summary>
	public AuthenticationHeaderValue AppCredentials() =>
		new("Basic", PayPalAuthHandler.BasicCredentials(_settings.ClientId, _settings.ClientSecret));

	public async Task<PayPalResponse<T>> SendAsync<T>(Task<ApiResponse<T>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<PayPalResponse<T>>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);
		else if (response.Error != null)
			result.Error = Unreadable(response.Error.InnerException?.Message ?? response.Error.Message);
		else
			result.Value = response.Content;

		return result;
	}

	public async Task<PayPalResponse> SendEmptyAsync(Task<ApiResponse<string>> call)
	{
		using var response = await call.ConfigureAwait(false);

		var result = Start<PayPalResponse>(response.StatusCode, response.Headers);
		if (!response.IsSuccessStatusCode)
			Fail(result, response.Error?.Content);

		return result;
	}

	/// <summary>Sends a request built by hand and reads the JSON answer.</summary>
	public Task<PayPalResponse<T>> SendRequestAsync<T>(HttpRequestMessage request, PayPalRequestOptions? requestOptions, CancellationToken cancellationToken) =>
		SendRequestAsync(request, requestOptions, body => JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(body), JsonSettings), cancellationToken);

	/// <summary>Sends a request built by hand; <paramref name="read"/> turns a successful body into the value.</summary>
	public async Task<PayPalResponse<T>> SendRequestAsync<T>(HttpRequestMessage request, PayPalRequestOptions? requestOptions, Func<byte[], T?> read, CancellationToken cancellationToken)
	{
		using (request)
		{
			// A header the request already carries is kept.
			foreach (var header in Headers(requestOptions).Where(header => !request.Headers.Contains(header.Key)))
				request.Headers.TryAddWithoutValidation(header.Key, header.Value);

			using var response = await _http.SendAsync(request, cancellationToken).ConfigureAwait(false);
			var body = response.Content == null ? Array.Empty<byte>() : await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);

			var result = Start<PayPalResponse<T>>(response.StatusCode, response.Headers);
			if (!response.IsSuccessStatusCode)
			{
				Fail(result, Encoding.UTF8.GetString(body));
				return result;
			}

			try
			{
				result.Value = read(body);
			}
			catch (JsonException ex)
			{
				result.Error = Unreadable(ex.Message);
			}

			return result;
		}
	}

	public static StringContent Json(object value) =>
		new(JsonConvert.SerializeObject(value, JsonSettings), Encoding.UTF8, "application/json");

	/// <summary>
	/// A body that is plain JSON, or <c>multipart/form-data</c> with the JSON in the <c>input</c> field when files are
	/// attached.
	/// </summary>
	public static HttpContent JsonWithFiles(object? request, IEnumerable<PayPalFile>? files, string partName)
	{
		var attached = files?.ToList();
		if (attached == null || attached.Count == 0)
			return Json(request ?? new object());

		var form = new MultipartFormDataContent();
		if (request != null)
			form.Add(Json(request), "\"input\"");

		foreach (var file in attached)
		{
			var part = new StreamContent(file.Content);
			part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? GuessContentType(file.FileName));
			form.Add(part, "\"" + (file.PartName ?? partName) + "\"", "\"" + file.FileName.Replace("\"", "") + "\"");
		}

		return form;
	}

	private static string GuessContentType(string fileName) =>
		Path.GetExtension(fileName).ToLowerInvariant() switch
		{
			".jpg" or ".jpeg" => "image/jpeg",
			".gif" => "image/gif",
			".png" => "image/png",
			".pdf" => "application/pdf",
			_ => "application/octet-stream"
		};

	private static TResponse Start<TResponse>(HttpStatusCode status, HttpResponseHeaders headers) where TResponse : PayPalResponse, new() =>
		new()
		{
			StatusCode = status,
			DebugId = headers.TryGetValues(DebugIdHeader, out var ids) ? ids.FirstOrDefault() : null
		};

	private static void Fail(PayPalResponse result, string? body)
	{
		result.Error = ParseError(body, result.StatusCode);
		result.DebugId ??= result.Error.DebugId;
	}

	private static PayPalError Unreadable(string message) => new() { Name = "UNREADABLE_RESPONSE", Message = "Unreadable response: " + message };

	private static PayPalError ParseError(string? body, HttpStatusCode status)
	{
		try
		{
			if (!string.IsNullOrEmpty(body))
			{
				var json = JsonConvert.DeserializeObject<JObject>(body!, JsonSettings);
				if (json != null)
				{
					var error = json.ToObject<PayPalError>(JsonSerializer.Create(JsonSettings))!;
					// The sign-in endpoints answer with "error" and "error_description" instead.
					error.Name ??= (string?)json["error"];
					error.Message ??= (string?)json["error_description"];
					if (error.Name != null || error.Message != null)
						return error;
				}
			}
		}
		catch (Exception ex) when (ex is JsonException || ex is ArgumentException)
		{
		}

		return new PayPalError
		{
			Name = "HTTP_ERROR",
			Message = string.Format(CultureInfo.InvariantCulture, "PayPal returned HTTP {0} without an error body.", (int)status)
		};
	}
}
