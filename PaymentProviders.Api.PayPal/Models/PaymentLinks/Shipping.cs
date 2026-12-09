using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Shipping fee for this item. Shipping fee is displayed separately to customers during checkout.</summary>
public class Shipping
{
    /// <summary>The method used to calculate shipping costs.</summary>
    /// <seealso cref="PaymentLinkShippingType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The shipping value or reference. For FLAT, enter the fixed cost (e.g., "5" for $5.00). For PREFERENCE, must be set to "PROFILE".</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
