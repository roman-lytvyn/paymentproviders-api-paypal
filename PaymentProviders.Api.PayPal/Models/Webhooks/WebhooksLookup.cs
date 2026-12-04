using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The webhook lookup details.</summary>
public class WebhooksLookup
{
    /// <summary>The ID of the webhook lookup.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The application client ID.</summary>
    [JsonProperty("client_id")]
    public string? ClientId { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
