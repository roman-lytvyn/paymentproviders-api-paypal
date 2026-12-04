using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Acknowledges that the customer returned an item for a dispute, by ID.</summary>
public class AcknowledgeReturnItemRequest
{
	[JsonProperty("note")]
	public string? Note { get; set; }

	/// <summary>The type of acknowledgement allowed for the merchant after the customer has returned the item. The merchant can update whether the item was received and is as expected or if the item was not received.</summary>
	[JsonProperty("acknowledgement_type")]
	public string? AcknowledgementType { get; set; }
}
