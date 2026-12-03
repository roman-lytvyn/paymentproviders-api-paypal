using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The cancel subscription request details.</summary>
public class SubscriptionCancelRequest
{
    /// <summary>The reason for the cancellation of a subscription.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
