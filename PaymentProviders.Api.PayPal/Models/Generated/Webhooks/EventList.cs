using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A list of webhooks events.</summary>
public class EventList
{
    /// <summary>An array of webhooks events.</summary>
    [JsonProperty("events")]
    public List<PayPalEvent>? Events { get; set; }

    /// <summary>The number of items in each range of results. Note that the response might have fewer items than the requested <c>page_size</c> value.</summary>
    [JsonProperty("count")]
    public long? Count { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
