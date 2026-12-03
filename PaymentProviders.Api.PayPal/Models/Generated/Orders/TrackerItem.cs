using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details of the items in the shipment.</summary>
public class TrackerItem
{
    /// <summary>The item name or title.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The item quantity. Must be a whole number.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>The stock keeping unit (SKU) for the item. This can contain unicode characters.</summary>
    [JsonProperty("sku")]
    public string? Sku { get; set; }

    /// <summary>The URL to the item being purchased. Visible to buyer and used in buyer experiences.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>The URL of the item's image. Supported image formats: JPEG (.jpg, .jpeg), PNG (.png), GIF (.gif).</summary>
    [JsonProperty("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>The Universal Product Code of the item.</summary>
    [JsonProperty("upc")]
    public UniversalProductCode? Upc { get; set; }
}
