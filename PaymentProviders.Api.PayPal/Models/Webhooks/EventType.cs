using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An event type.</summary>
public class EventType
{
    /// <summary>The unique event name. Note: To subscribe to all events, including events as they are added, specify an <c>*</c> as the value to represent a wildcard.</summary>
    /// <seealso cref="PayPalEventTypes"/>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>A human-readable description of the event.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The status of a webhook event.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Identifier for the event type example: 1.0/2.0 etc.</summary>
    [JsonProperty("resource_versions")]
    public List<string>? ResourceVersions { get; set; }
}
