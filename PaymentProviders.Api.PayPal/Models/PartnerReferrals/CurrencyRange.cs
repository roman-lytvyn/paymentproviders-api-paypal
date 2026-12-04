using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The currency range, from the minimum inclusive amount to the maximum inclusive amount.</summary>
public class CurrencyRange
{
    /// <summary>The minimum inclusive amount for the range.</summary>
    [JsonProperty("minimum_amount")]
    public Money? MinimumAmount { get; set; }

    /// <summary>The maximum inclusive amount for the range.</summary>
    [JsonProperty("maximum_amount")]
    public Money? MaximumAmount { get; set; }
}
