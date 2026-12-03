using System.Globalization;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

public sealed partial class WebhooksService
{
	/// <summary>
	/// Verify webhook signature. Verifies a webhook signature. To verify without a call to PayPal use
	/// <see cref="PayPalWebhookVerifier"/>.
	/// </summary>
	/// <param name="headers">The <c>PayPal-*</c> headers of the notification.</param>
	/// <param name="webhookId">The ID of the webhook as configured in your Developer Portal account.</param>
	/// <param name="eventBody">The request body of the notification, exactly as received; it is sent on unchanged.</param>
	public Task<PayPalResponse<VerifyWebhookSignatureResponse>> VerifySignatureAsync(PayPalWebhookHeaders headers, string webhookId, string eventBody,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendRequestAsync<VerifyWebhookSignatureResponse>(
			new HttpRequestMessage(HttpMethod.Post, "/v1/notifications/verify-webhook-signature")
			{
				Content = new StringContent(VerificationBody(headers, webhookId, eventBody), Encoding.UTF8, "application/json")
			},
			requestOptions,
			cancellationToken);

	private static string VerificationBody(PayPalWebhookHeaders headers, string webhookId, string eventBody)
	{
		if (headers == null)
			throw new ArgumentNullException(nameof(headers));

		// The body is embedded as it is, so it has to be exactly one JSON object; anything else could add fields.
		try
		{
			JsonConvert.DeserializeObject<JObject>(eventBody, new JsonSerializerSettings { CheckAdditionalContent = true, DateParseHandling = DateParseHandling.None });
		}
		catch (JsonException ex)
		{
			throw new ArgumentException("The event body is not a JSON object.", nameof(eventBody), ex);
		}

		using var text = new StringWriter(CultureInfo.InvariantCulture);
		using (var json = new JsonTextWriter(text))
		{
			void Property(string name, string? value)
			{
				json.WritePropertyName(name);
				json.WriteValue(value);
			}

			json.WriteStartObject();
			Property("auth_algo", headers.AuthAlgorithm);
			Property("cert_url", headers.CertUrl);
			Property("transmission_id", headers.TransmissionId);
			Property("transmission_sig", headers.TransmissionSignature);
			Property("transmission_time", headers.TransmissionTime);
			Property("webhook_id", webhookId);
			json.WritePropertyName("webhook_event");
			json.WriteRawValue(eventBody);
			json.WriteEndObject();
		}

		return text.ToString();
	}
}
