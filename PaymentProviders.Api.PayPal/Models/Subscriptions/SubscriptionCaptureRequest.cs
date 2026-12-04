using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The charge amount from the subscriber.</summary>
public class SubscriptionCaptureRequest
{
    /// <summary>The reason or note for the subscription charge.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The type of capture.</summary>
    [JsonProperty("capture_type")]
    public string? CaptureType { get; set; }

    /// <summary>The amount of the outstanding balance. This value cannot be greater than the current outstanding balance amount.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }
}
