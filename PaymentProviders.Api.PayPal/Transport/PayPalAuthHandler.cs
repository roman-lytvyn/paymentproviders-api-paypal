using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Transport;

/// <summary>
/// Signs requests with an access token obtained from the client ID and secret, reusing the token until shortly before
/// it expires. When PayPal refuses to issue a token, its answer becomes the answer of the call.
/// </summary>
internal sealed class PayPalAuthHandler : DelegatingHandler
{
	private static readonly TimeSpan ExpiryMargin = TimeSpan.FromSeconds(60);

	private readonly SemaphoreSlim _lock = new(1, 1);

	private readonly string _credentials;

	private readonly Uri _tokenUri;

	private volatile Token? _token;

	public PayPalAuthHandler(string clientId, string clientSecret, Uri baseAddress, HttpMessageHandler innerHandler) : base(innerHandler)
	{
		_credentials = BasicCredentials(clientId, clientSecret);
		_tokenUri = new Uri(baseAddress, "/v1/oauth2/token");
	}

	/// <summary>The client ID and secret as the value of a <c>Basic</c> authorization header.</summary>
	public static string BasicCredentials(string clientId, string clientSecret) =>
		Convert.ToBase64String(Encoding.UTF8.GetBytes(clientId + ":" + clientSecret));

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		// The caller brought a token of their own.
		if (request.Headers.Authorization != null || request.Headers.Contains("Authorization"))
			return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

		var token = _token;
		if (token == null || token.ExpiresAt <= DateTimeOffset.UtcNow)
		{
			await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
			try
			{
				token = _token;
				if (token == null || token.ExpiresAt <= DateTimeOffset.UtcNow)
				{
					var (issued, failure) = await RequestTokenAsync(request, cancellationToken).ConfigureAwait(false);
					if (failure != null)
						return failure;

					_token = token = issued;
				}
			}
			finally
			{
				_lock.Release();
			}
		}

		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token!.Value);

		var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
		if (response.StatusCode == HttpStatusCode.Unauthorized)
			Interlocked.CompareExchange(ref _token, null, token);

		return response;
	}

	private async Task<(Token? Token, HttpResponseMessage? Failure)> RequestTokenAsync(HttpRequestMessage original, CancellationToken cancellationToken)
	{
		using var request = new HttpRequestMessage(HttpMethod.Post, _tokenUri)
		{
			Content = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("grant_type", "client_credentials") })
		};
		request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _credentials);
		request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

		var requestedAt = DateTimeOffset.UtcNow;
		using var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
		var body = response.Content == null ? "" : await response.Content.ReadAsStringAsync().ConfigureAwait(false);

		var status = response.StatusCode;
		if (response.IsSuccessStatusCode)
		{
			TokenBody? parsed = null;
			try
			{
				parsed = JsonConvert.DeserializeObject<TokenBody>(body);
			}
			catch (JsonException)
			{
			}

			if (!string.IsNullOrEmpty(parsed?.AccessToken))
				return (new Token(parsed!.AccessToken!, requestedAt + TimeSpan.FromSeconds(parsed.ExpiresIn) - ExpiryMargin), null);

			status = HttpStatusCode.BadGateway;
			body = "{\"error\":\"invalid_token_response\",\"error_description\":\"PayPal returned no access token.\"}";
		}

		var failure = new HttpResponseMessage(status)
		{
			RequestMessage = original,
			Content = new StringContent(body, Encoding.UTF8, "application/json")
		};
		if (response.Headers.TryGetValues(PayPalTransport.DebugIdHeader, out var debugIds))
			failure.Headers.TryAddWithoutValidation(PayPalTransport.DebugIdHeader, debugIds);

		return (null, failure);
	}

	private sealed class Token
	{
		public Token(string value, DateTimeOffset expiresAt)
		{
			Value = value;
			ExpiresAt = expiresAt;
		}

		public string Value { get; }

		public DateTimeOffset ExpiresAt { get; }
	}

	private sealed class TokenBody
	{
		[JsonProperty("access_token")]
		public string? AccessToken { get; set; }

		[JsonProperty("expires_in")]
		public int ExpiresIn { get; set; }
	}
}
