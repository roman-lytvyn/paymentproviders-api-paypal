using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The pricing tier details.</summary>
public class PricingTier
{
    /// <summary>The starting quantity for the tier.</summary>
    [JsonProperty("starting_quantity")]
    public string? StartingQuantity { get; set; }

    /// <summary>The ending quantity for the tier. Optional for the last tier.</summary>
    [JsonProperty("ending_quantity")]
    public string? EndingQuantity { get; set; }

    /// <summary>The pricing amount for the tier.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }
}
