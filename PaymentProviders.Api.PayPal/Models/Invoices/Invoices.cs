using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An array of merchant invoices. Includes the total invoices count and HATEOAS links for navigation.</summary>
public class Invoices
{
    /// <summary>The total number of pages that are available for the search criteria. Note: Clients MUST NOT assume that the value of total_pages is constant. The value MAY change from one request to the next</summary>
    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    /// <summary>The total number of invoices that match the search criteria. Note: Clients MUST NOT assume that the value of <c>total_items</c> is constant. The value MAY change from one request to the next.</summary>
    [JsonProperty("total_items")]
    public long? TotalItems { get; set; }

    /// <summary>The list of invoices that match the search criteria.</summary>
    [JsonProperty("items")]
    public List<Invoice>? Items { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
