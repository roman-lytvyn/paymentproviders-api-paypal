using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Option available for the item.</summary>
public class DimensionOption
{
    /// <summary>The display label for this option (e.g., "Large").</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>Unit Price of this option, including value and currency code.</summary>
    [JsonProperty("unit_amount")]
    public Money? UnitAmount { get; set; }
}
