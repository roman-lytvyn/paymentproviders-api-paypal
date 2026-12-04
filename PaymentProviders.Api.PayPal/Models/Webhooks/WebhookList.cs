using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A list of webhooks.</summary>
public class WebhookList
{
    /// <summary>An array of webhooks.</summary>
    [JsonProperty("webhooks")]
    public List<Webhook>? Webhooks { get; set; }
}
