namespace PaymentProviders.Api.PayPal;

/// <summary>Connection settings of a <see cref="PayPalApiClient"/>.</summary>
public class PayPalApiSettings
{
	/// <summary>Client ID of the REST API app.</summary>
	public string ClientId { get; set; } = null!;

	/// <summary>Secret of the REST API app.</summary>
	public string ClientSecret { get; set; } = null!;

	/// <summary>Environment the credentials belong to. The default is the sandbox.</summary>
	public PayPalEnvironment Environment { get; set; } = PayPalEnvironment.Sandbox;

	/// <summary>Partner build notation (BN) code, sent as <c>PayPal-Partner-Attribution-Id</c>.</summary>
	public string? PartnerAttributionId { get; set; }

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
