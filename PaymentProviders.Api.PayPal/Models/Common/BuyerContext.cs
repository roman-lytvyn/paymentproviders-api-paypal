using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The buyer context for the refund transaction.</summary>
public class BuyerContext
{
    /// <summary>The PayPal generated transaction ID associated with the buyer's refund.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>The URL for the buyer to view the transaction details.</summary>
    [JsonProperty("transaction_details_url")]
    public string? TransactionDetailsUrl { get; set; }

    /// <summary>The date and time when the buyer's refund transaction was created, in Internet date and time format.</summary>
    [JsonProperty("transaction_create_time")]
    public string? TransactionCreateTime { get; set; }

    /// <summary>The date and time when the buyer's refund transaction was last updated, in Internet date and time format.</summary>
    [JsonProperty("transaction_update_time")]
    public string? TransactionUpdateTime { get; set; }
}
