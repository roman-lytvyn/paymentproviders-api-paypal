using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tax details.</summary>
public class TaxesOverride
{
    /// <summary>The tax percentage on the billing amount.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }

    /// <summary>Indicates whether the tax was already included in the billing amount.</summary>
    [JsonProperty("inclusive")]
    public bool? Inclusive { get; set; }
}
