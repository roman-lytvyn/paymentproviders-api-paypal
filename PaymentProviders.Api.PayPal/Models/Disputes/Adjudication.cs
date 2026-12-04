using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The Adjudication details for the dispute.</summary>
public class Adjudication
{
    /// <summary>The type of adjudication.</summary>
    /// <seealso cref="AdjudicationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The date and time when the adjudication was done, in Internet date and time format.</summary>
    [JsonProperty("adjudication_time")]
    public string? AdjudicationTime { get; set; }

    /// <summary>The reason for the adjudication type.</summary>
    /// <seealso cref="AdjudicationReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The dispute life cycle stage during the adjudication.</summary>
    /// <seealso cref="DisputeLifecycleStage"/>
    [JsonProperty("dispute_life_cycle_stage")]
    public string? DisputeLifeCycleStage { get; set; }
}
