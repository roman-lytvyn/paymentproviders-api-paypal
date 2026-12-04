using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The list of subscriptions.</summary>
public class SubscriptionCollection
{
    /// <summary>An array of subscriptions.</summary>
    [JsonProperty("subscriptions")]
    public List<Subscription>? Subscriptions { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
