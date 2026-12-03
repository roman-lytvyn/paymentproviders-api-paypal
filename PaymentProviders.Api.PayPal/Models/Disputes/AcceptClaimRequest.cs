using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Accepts liability for a claim, by ID.</summary>
public class AcceptClaimRequest
{
	/// <summary>Notes for acceptance of the customer's claim.</summary>
	[JsonProperty("note")]
	public string? Note { get; set; }

	/// <summary>Reason for acceptance of the customer's claim.</summary>
	[JsonProperty("accept_claim_reason")]
	public string? AcceptClaimReason { get; set; }

	/// <summary>The ID of the invoice for the refund.</summary>
	[JsonProperty("invoice_id")]
	public string? InvoiceId { get; set; }

	/// <summary>The refund type proposed by the merchant for the dispute.</summary>
	[JsonProperty("accept_claim_type")]
	public string? AcceptClaimType { get; set; }

	[JsonProperty("refund_amount")]
	public Money? RefundAmount { get; set; }

	[JsonProperty("return_shipping_address")]
	public DisputeAddressPortable? ReturnShippingAddress { get; set; }
}
