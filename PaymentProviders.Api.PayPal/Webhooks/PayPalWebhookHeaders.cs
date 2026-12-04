namespace PaymentProviders.Api.PayPal;

/// <summary>The headers PayPal sends with a webhook notification to prove where it comes from.</summary>
public class PayPalWebhookHeaders
{
	/// <summary><c>PAYPAL-TRANSMISSION-ID</c>.</summary>
	public string? TransmissionId { get; set; }

	/// <summary><c>PAYPAL-TRANSMISSION-TIME</c>.</summary>
	public string? TransmissionTime { get; set; }

	/// <summary><c>PAYPAL-TRANSMISSION-SIG</c>.</summary>
	public string? TransmissionSignature { get; set; }

	/// <summary><c>PAYPAL-CERT-URL</c>.</summary>
	public string? CertUrl { get; set; }

	/// <summary><c>PAYPAL-AUTH-ALGO</c>.</summary>
	public string? AuthAlgorithm { get; set; }

	/// <summary>Reads the headers with <paramref name="header"/>, which returns a header's value by its name.</summary>
	public static PayPalWebhookHeaders From(Func<string, string?> header) => new()
	{
		TransmissionId = header("PAYPAL-TRANSMISSION-ID"),
		TransmissionTime = header("PAYPAL-TRANSMISSION-TIME"),
		TransmissionSignature = header("PAYPAL-TRANSMISSION-SIG"),
		CertUrl = header("PAYPAL-CERT-URL"),
		AuthAlgorithm = header("PAYPAL-AUTH-ALGO")
	};
}
