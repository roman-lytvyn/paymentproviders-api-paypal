using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The suspend subscription request details.</summary>
public class SubscriptionSuspendRequest
{
    /// <summary>The reason for suspension of the Subscription.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
