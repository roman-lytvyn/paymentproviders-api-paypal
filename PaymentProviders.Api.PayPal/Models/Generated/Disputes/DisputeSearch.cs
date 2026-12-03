using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An array of disputes. Includes links that enable you to navigate through the response.</summary>
public class DisputeSearch
{
    /// <summary>An array of disputes that match the filter criteria. Sorted in latest to earliest creation time order.</summary>
    [JsonProperty("items")]
    public List<DisputeInfo>? Items { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<DisputeLinkDescription>? Links { get; set; }
}
