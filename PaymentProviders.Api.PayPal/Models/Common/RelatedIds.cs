using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Identifiers related to a specific resource.</summary>
public class RelatedIds
{
    /// <summary>Order ID related to the resource.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>Authorization ID related to the resource.</summary>
    [JsonProperty("authorization_id")]
    public string? AuthorizationId { get; set; }

    /// <summary>Capture ID related to the resource.</summary>
    [JsonProperty("capture_id")]
    public string? CaptureId { get; set; }
}
