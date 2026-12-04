using System.Text;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Services;

public sealed partial class OrdersService
{
	/// <summary>
	/// Get public callback verification certificate. Returns the public X.509 certificate (PEM-encoded) for the
	/// specified certificate id. Merchants use this certificate to verify the signature of PayPal callback requests.
	/// </summary>
	public Task<PayPalResponse<string>> GetCallbackCertificateAsync(string certId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendRequestAsync(
			new HttpRequestMessage(HttpMethod.Get, "/v2/checkout/callback/certs/" + Uri.EscapeDataString(certId)),
			requestOptions,
			body =>
			{
				var text = Encoding.UTF8.GetString(body).Trim();
				// The certificate arrives as plain text or as a JSON string.
				return text.StartsWith("\"", StringComparison.Ordinal) ? JsonConvert.DeserializeObject<string>(text) : text;
			},
			cancellationToken);
}
