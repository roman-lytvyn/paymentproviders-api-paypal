using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The activate subscription request details.</summary>
public class SubscriptionActivateRequest
{
    /// <summary>The reason for activation of a subscription. Required to reactivate the subscription.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
