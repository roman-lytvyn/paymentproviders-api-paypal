using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for a product in the collection response.</summary>
public class ProductCollectionElement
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

    /// <summary>The date and time when the product was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
