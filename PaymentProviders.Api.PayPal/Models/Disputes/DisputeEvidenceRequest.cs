using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Provides evidence for a dispute, by ID. Appeals a dispute, by ID.</summary>
public class DisputeEvidenceRequest
{
	[JsonProperty("evidences")]
	public List<Evidence>? Evidences { get; set; }

	[JsonProperty("return_shipping_address")]
	public DisputeAddressPortable? ReturnShippingAddress { get; set; }
}
