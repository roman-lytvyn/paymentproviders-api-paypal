using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The merchant preferences for a subscription.</summary>
public class MerchantPreferences
{
    /// <summary>The URL where the customer is redirected after the customer approves the payment.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the customer is redirected after the customer cancels the payment.</summary>
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }
}
