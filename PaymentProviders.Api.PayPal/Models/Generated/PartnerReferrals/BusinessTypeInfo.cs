using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type and subtype of the business.</summary>
public class BusinessTypeInfo
{
    /// <summary>Type of business entity like corporation, sole prop, governmental.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The sub classification of the business type.</summary>
    [JsonProperty("subtype")]
    public string? Subtype { get; set; }
}
