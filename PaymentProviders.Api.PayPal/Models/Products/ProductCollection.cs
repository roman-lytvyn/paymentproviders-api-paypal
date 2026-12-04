using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The list of products, with details.</summary>
public class ProductCollection
{
    /// <summary>An array of products.</summary>
    [JsonProperty("products")]
    public List<ProductCollectionElement>? Products { get; set; }

    /// <summary>The total number of items.</summary>
    [JsonProperty("total_items")]
    public long? TotalItems { get; set; }

    /// <summary>The total number of pages.</summary>
    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
