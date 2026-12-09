using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Simulates a mock webhook event.</summary>
public class SimulateEvent
{
    /// <summary>The ID of the webhook. If omitted, the URL is required.</summary>
    [JsonProperty("webhook_id")]
    public string? WebhookId { get; set; }

    /// <summary>The URL for the webhook endpoint. If omitted, the webhook ID is required.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>The event name. Specify one of the subscribed events. For each request, provide only one event.</summary>
    /// <seealso cref="PayPalEventTypes"/>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>The identifier for event type ex: 1.0/2.0 etc.</summary>
    [JsonProperty("resource_version")]
    public string? ResourceVersion { get; set; }
}
