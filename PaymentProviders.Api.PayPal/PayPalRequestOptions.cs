namespace PaymentProviders.Api.PayPal;

/// <summary>Headers of a single call.</summary>
public class PayPalRequestOptions
{
	/// <summary>
	/// Unique ID of the request, sent as <c>PayPal-Request-Id</c>. Repeating a POST with the same ID does not perform
	/// the action twice; not every operation supports it.
	/// </summary>
	public string? RequestId { get; set; }

	/// <summary>
	/// <c>PayPal-Auth-Assertion</c> header: identifies the merchant you act on behalf of. Build it with
	/// <see cref="PayPalAuthAssertion"/>.
	/// </summary>
	public string? AuthAssertion { get; set; }

	/// <summary>Partner build notation (BN) code of this call; overrides <see cref="PayPalApiSettings.PartnerAttributionId"/>.</summary>
	public string? PartnerAttributionId { get; set; }

	/// <summary><c>PayPal-Mock-Response</c> header: simulates an error in the sandbox.</summary>
	public string? MockResponse { get; set; }

	/// <summary><c>Prefer</c> header, for example <c>return=representation</c>.</summary>
	public string? Prefer { get; set; }

	/// <summary><c>PayPal-Client-Metadata-Id</c> header.</summary>
	public string? ClientMetadataId { get; set; }

	/// <summary><c>PayPal-Enforce-ISO8601-Format</c> header.</summary>
	public bool? EnforceIso8601Format { get; set; }

	/// <summary>
	/// Access token to use instead of the app's own, for calls made for a user who signed in with PayPal
	/// (for example <c>Identity</c>).
	/// </summary>
	public string? AccessToken { get; set; }
}
