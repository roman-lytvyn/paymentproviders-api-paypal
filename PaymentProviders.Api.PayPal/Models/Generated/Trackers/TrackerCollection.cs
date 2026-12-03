using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The add tracking information for one or more transactions response details.</summary>
public class TrackerCollection
{
    /// <summary>An array of tracking information for shipments.</summary>
    [JsonProperty("trackers")]
    public List<TrackingTracker>? Trackers { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
