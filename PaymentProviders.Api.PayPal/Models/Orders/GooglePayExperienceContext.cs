using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customizes the payer experience during the approval process for the payment.</summary>
public class GooglePayExperienceContext
{
    /// <summary>The URL where the customer is redirected after the customer approves the payment.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the customer is redirected after the customer cancels the payment.</summary>
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }
}
