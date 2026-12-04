using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A list of webhook lookups.</summary>
public class WebhookLookupList
{
    /// <summary>An array of webhook lookups.</summary>
    [JsonProperty("webhooks_lookups")]
    public List<WebhooksLookup>? WebhooksLookups { get; set; }
}
