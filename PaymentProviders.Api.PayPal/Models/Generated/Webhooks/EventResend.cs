using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Resends a webhook event notification, by ID.</summary>
public class EventResend
{
    /// <summary>An array of webhook account IDs.</summary>
    [JsonProperty("webhook_ids")]
    public List<string>? WebhookIds { get; set; }
}
