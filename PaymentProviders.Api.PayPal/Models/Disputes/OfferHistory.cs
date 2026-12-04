using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The offer history.</summary>
public class OfferHistory
{
    /// <summary>The date and time when the event occurred, in Internet date and time format.</summary>
    [JsonProperty("offer_time")]
    public string? OfferTime { get; set; }

    /// <summary>The event-related actor.</summary>
    /// <seealso cref="OfferHistoryActor"/>
    [JsonProperty("actor")]
    public string? Actor { get; set; }

    /// <summary>The type of the history event.</summary>
    /// <seealso cref="OfferHistoryEventType"/>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>The merchant-proposed offer type for the dispute.</summary>
    /// <seealso cref="OfferType"/>
    [JsonProperty("offer_type")]
    public string? OfferType { get; set; }

    /// <summary>The offer amount.</summary>
    [JsonProperty("offer_amount")]
    public Money? OfferAmount { get; set; }

    /// <summary>The user submitted notes.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>The dispute life cycle stage during the offer event.</summary>
    /// <seealso cref="DisputeLifecycleStage"/>
    [JsonProperty("dispute_life_cycle_stage")]
    public string? DisputeLifeCycleStage { get; set; }
}
