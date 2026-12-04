using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The add tracking information for multiple PayPal transactions response details.</summary>
public class BatchTrackerCollection
{
    /// <summary>The batch header.</summary>
    [JsonProperty("tracker_identifiers")]
    public List<TrackerIdentifier>? TrackerIdentifiers { get; set; }

    /// <summary>An array of error responses.</summary>
    [JsonProperty("errors")]
    public List<PayPalErrorInfo>? Errors { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
