using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>List of payment resources.</summary>
public class ListPaymentResourceResponse
{
    /// <summary>List of resources.</summary>
    [JsonProperty("resources")]
    public List<PaymentResourceBaseResponse>? Resources { get; set; }

    /// <summary>Total number of payment resources.</summary>
    [JsonProperty("total_items")]
    public long? TotalItems { get; set; }

    /// <summary>Total number of pages.</summary>
    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
