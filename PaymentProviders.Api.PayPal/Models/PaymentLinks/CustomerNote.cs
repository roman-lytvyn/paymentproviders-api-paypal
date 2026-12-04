using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Label for a custom field to collect additional information from customers about this item (e.g., "Engraving text" or "Special instructions"). Can be set as mandatory.</summary>
public class CustomerNote
{
    /// <summary>Whether this custom field is required for checkout. Set to true to make the field mandatory.</summary>
    [JsonProperty("required")]
    public bool? Required { get; set; }

    /// <summary>The label displayed to customers for this custom input field (e.g., "Enter engraving text" or "Delivery instructions").</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }
}
