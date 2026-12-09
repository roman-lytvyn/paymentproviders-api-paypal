using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An API resource denoting a request to securely store a SEPA Debit.</summary>
public class SepaDebitRequest
{
    [JsonProperty("mandate_intent")]
    public dynamic? MandateIntent { get; set; }

    /// <summary>Customizes the payer experience during the approval process for the payment.</summary>
    [JsonProperty("experience_context")]
    public SepaDebitExperienceContext? ExperienceContext { get; set; }
}
