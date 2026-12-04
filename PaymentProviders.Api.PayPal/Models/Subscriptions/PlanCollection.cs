using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The list of plans with details.</summary>
public class PlanCollection
{
    /// <summary>An array of plans.</summary>
    [JsonProperty("plans")]
    public List<SubscriptionPlan>? Plans { get; set; }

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
