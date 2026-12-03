using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PaymentProviders.Api.PayPal;

/// <summary>
/// Verifies the signature of webhook notifications on your own server. The certificate named in the notification is
/// downloaded once, only from <c>paypal.com</c> over HTTPS, so create the verifier once and share it. Notifications
/// from the webhooks simulator cannot be verified with your webhook ID; PayPal signs them with the ID
/// <c>WEBHOOK_ID</c>.
/// </summary>
public class PayPalWebhookVerifier
{
	private readonly ConcurrentDictionary<string, byte[]> _certificates = new();

	private readonly HttpClient _http;

	/// <summary>Creates the verifier.</summary>
	/// <param name="innerHandler">Handler that downloads the certificate; one that follows no redirects when omitted.</param>
	public PayPalWebhookVerifier(HttpMessageHandler? innerHandler = null)
	{
		_http = new HttpClient(innerHandler ?? new HttpClientHandler { AllowAutoRedirect = false });
	}

	/// <summary>Whether the notification was signed by PayPal for the given webhook.</summary>
	/// <param name="headers">The <c>PayPal-*</c> headers of the notification.</param>
	/// <param name="webhookId">The ID of your webhook.</param>
	/// <param name="body">The raw request body, exactly as received.</param>
	public async Task<bool> VerifyAsync(PayPalWebhookHeaders headers, string webhookId, byte[] body, CancellationToken cancellationToken = default)
	{
		if (headers == null)
			throw new ArgumentNullException(nameof(headers));
		if (body == null)
			throw new ArgumentNullException(nameof(body));

		if (string.IsNullOrEmpty(headers.TransmissionId) || string.IsNullOrEmpty(headers.TransmissionTime)
		    || string.IsNullOrEmpty(headers.TransmissionSignature) || string.IsNullOrEmpty(webhookId))
			return false;

		if (!string.IsNullOrEmpty(headers.AuthAlgorithm) && !string.Equals(headers.AuthAlgorithm, "SHA256withRSA", StringComparison.OrdinalIgnoreCase))
			return false;

		if (!IsPayPalUrl(headers.CertUrl, out var certUrl))
			return false;

		byte[] signature;
		try
		{
			signature = Convert.FromBase64String(headers.TransmissionSignature!);
		}
		catch (FormatException)
		{
			return false;
		}

		var certificate = await CertificateAsync(certUrl!, cancellationToken).ConfigureAwait(false);
		if (certificate == null)
			return false;

		var message = Encoding.UTF8.GetBytes(string.Join("|",
			headers.TransmissionId, headers.TransmissionTime, webhookId, Crc32(body).ToString(CultureInfo.InvariantCulture)));

		using var x509 = Load(certificate);
		using var key = x509.GetRSAPublicKey();
		return key != null && key.VerifyData(message, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
	}

	/// <summary>Whether the notification was signed by PayPal for the given webhook.</summary>
	public Task<bool> VerifyAsync(PayPalWebhookHeaders headers, string webhookId, string body, CancellationToken cancellationToken = default) =>
		VerifyAsync(headers, webhookId, Encoding.UTF8.GetBytes(body ?? throw new ArgumentNullException(nameof(body))), cancellationToken);

	private static bool IsPayPalUrl(string? url, out Uri? uri) =>
		Uri.TryCreate(url, UriKind.Absolute, out uri)
		&& uri.Scheme == Uri.UriSchemeHttps
		&& uri.UserInfo.Length == 0
		&& (uri.Host.Equals("paypal.com", StringComparison.OrdinalIgnoreCase) || uri.Host.EndsWith(".paypal.com", StringComparison.OrdinalIgnoreCase));

	private async Task<byte[]?> CertificateAsync(Uri url, CancellationToken cancellationToken)
	{
		if (_certificates.TryGetValue(url.AbsoluteUri, out var cached))
			return cached;

		using var response = await _http.GetAsync(url, cancellationToken).ConfigureAwait(false);
		if (!response.IsSuccessStatusCode)
			return null;

		var certificate = FromPem(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
		if (certificate != null)
			_certificates[url.AbsoluteUri] = certificate;

		return certificate;
	}

	/// <summary>The bytes of the first certificate of a PEM text.</summary>
	private static byte[]? FromPem(string pem)
	{
		const string begin = "-----BEGIN CERTIFICATE-----";
		var start = pem.IndexOf(begin, StringComparison.Ordinal);
		var end = pem.IndexOf("-----END CERTIFICATE-----", StringComparison.Ordinal);
		if (start < 0 || end <= start)
			return null;

		try
		{
			var bytes = Convert.FromBase64String(pem.Substring(start + begin.Length, end - start - begin.Length).Trim());
			using var certificate = Load(bytes);
			return bytes;
		}
		catch (Exception ex) when (ex is FormatException || ex is CryptographicException)
		{
			return null;
		}
	}

	private static X509Certificate2 Load(byte[] certificate) =>
#if NET10_0_OR_GREATER
		X509CertificateLoader.LoadCertificate(certificate);
#else
		new X509Certificate2(certificate);
#endif

	private static uint Crc32(byte[] data)
	{
		var crc = 0xFFFFFFFFu;
		foreach (var value in data)
		{
			crc ^= value;
			for (var bit = 0; bit < 8; bit++)
				crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
		}

		return ~crc;
	}
}
