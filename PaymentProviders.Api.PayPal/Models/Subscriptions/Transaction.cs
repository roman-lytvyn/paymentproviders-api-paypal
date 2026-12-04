using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The transaction details.</summary>
public class Transaction
{
    /// <summary>The status of the captured payment.</summary>
    /// <seealso cref="TransactionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The PayPal-generated transaction ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The breakdown details for the amount. Includes the gross, tax, fee, and shipping amounts.</summary>
    [JsonProperty("amount_with_breakdown")]
    public SubscriptionAmountWithBreakdown? AmountWithBreakdown { get; set; }

    /// <summary>The name of the customer.</summary>
    [JsonProperty("payer_name")]
    public PayPalName? PayerName { get; set; }

    /// <summary>The email ID of the customer.</summary>
    [JsonProperty("payer_email")]
    public string? PayerEmail { get; set; }

    /// <summary>The date and time when the transaction was processed, in Internet date and time format.</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }
}
