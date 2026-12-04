using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>One or more webhook objects.</summary>
public class Webhook
{
    /// <summary>The ID of the webhook.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The URL that is configured to listen on <c>localhost</c> for incoming <c>POST</c> notification messages that contain event information.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>An array of events to which to subscribe your webhook. To subscribe to all events, including events as they are added, specify the asterisk wild card. To replace the <c>event_types</c> array, specify the asterisk wild card. To list all supported events, list available events.</summary>
    [JsonProperty("event_types")]
    public List<EventType>? EventTypes { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
