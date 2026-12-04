using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The add tracking information for a PayPal transaction response details.</summary>
public class TrackerIdentifierCollection
{
    /// <summary>An array of tracking IDs.</summary>
    [JsonProperty("tracker_identifiers")]
    public List<TrackerIdentifier>? TrackerIdentifiers { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
