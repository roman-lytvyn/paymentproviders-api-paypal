using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The product details.</summary>
public class Product
{
    /// <summary>The ID of the product.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The product name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The product description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The product type. Indicates whether the product is physical or digital goods, or a service.</summary>
    /// <seealso cref="ProductType"/>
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

    /// <summary>The date and time when the product was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the product was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
