using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Defines a tip option that can be presented to the customer as a percentage of the invoice total. Note: This preset represents a tip configuration where the percentage value is applied during checkout to calculate the tip amount.</summary>
public class TipPreset
{
    /// <summary>The tip percentage ranging from <c>0</c> to <c>100</c> inclusive. Supports up to five decimal places.</summary>
    [JsonProperty("percent")]
    public string? Percent { get; set; }
}
