using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Provides supporting information for a dispute, by ID.</summary>
public class SupportingInfoRequest
{
	/// <summary>Any supporting notes.</summary>
	[JsonProperty("notes")]
	public string? Notes { get; set; }
}
