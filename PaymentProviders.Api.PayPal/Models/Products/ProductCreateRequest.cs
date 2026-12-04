using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The create product request details.</summary>
public class ProductCreateRequest
{
    /// <summary>The ID of the product. You can specify the SKU for the product. If you omit the ID, the system generates it. System-generated IDs have the <c>PROD-</c> prefix.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The product name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The product description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The product type. Indicates whether the product is physical or digital goods, or a service.</summary>
    /// <seealso cref="ProductCreateRequestType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The product category.</summary>
    /// <seealso cref="ProductCategory"/>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>The image URL for the product.</summary>
    [JsonProperty("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>The home page URL for the product.</summary>
    [JsonProperty("home_url")]
    public string? HomeUrl { get; set; }
}
