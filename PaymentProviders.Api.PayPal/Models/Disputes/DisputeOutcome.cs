using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The outcome of a dispute.</summary>
public class DisputeOutcome
{
    /// <summary>The outcome of a resolved dispute.</summary>
    /// <seealso cref="DisputeOutcomeCode"/>
    [JsonProperty("outcome_code")]
    public string? OutcomeCode { get; set; }

    /// <summary>The justification for the adjudication outcome.</summary>
    /// <seealso cref="AdjudicationReason"/>
    [JsonProperty("outcome_reason")]
    public string? OutcomeReason { get; set; }

    /// <summary>The amount that either the merchant or PayPal refunds the customer.</summary>
    [JsonProperty("amount_refunded")]
    public Money? AmountRefunded { get; set; }

    /// <summary>The asset that either the merchant or PayPal refunds the customer.</summary>
    [JsonProperty("asset_refunded")]
    public Cryptocurrency? AssetRefunded { get; set; }
}
