using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A webhook event notification.</summary>
public class PayPalEvent
{
    /// <summary>The ID of the webhook event notification.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The date and time when the webhook event notification was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The name of the resource related to the webhook notification event.</summary>
    [JsonProperty("resource_type")]
    public string? ResourceType { get; set; }

    /// <summary>The event version in the webhook notification.</summary>
    [JsonProperty("event_version")]
    public string? EventVersion { get; set; }

    /// <summary>The event that triggered the webhook event notification.</summary>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>A summary description for the event notification.</summary>
    [JsonProperty("summary")]
    public string? Summary { get; set; }

    /// <summary>The resource version in the webhook notification.</summary>
    [JsonProperty("resource_version")]
    public string? ResourceVersion { get; set; }

    /// <summary>The resource that triggered the webhook event notification.</summary>
    [JsonProperty("resource")]
    public Dictionary<string, object>? Resource { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
