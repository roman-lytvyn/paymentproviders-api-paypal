using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tracking response on creation of tracker.</summary>
public class Tracker
{
    /// <summary>The tracker id.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status of the item shipment.</summary>
    /// <seealso cref="TrackerStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>An array of details of items in the shipment.</summary>
    [JsonProperty("items")]
    public List<TrackerItem>? Items { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }

    /// <summary>The date and time when the transaction occurred, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the transaction was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }
}
