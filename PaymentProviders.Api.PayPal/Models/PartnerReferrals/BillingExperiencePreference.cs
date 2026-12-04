using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The preference that customizes the billing experience of the customer.</summary>
public class BillingExperiencePreference
{
    /// <summary>The ID of the payment web experience profile.</summary>
    [JsonProperty("experience_id")]
    public string? ExperienceId { get; set; }

    /// <summary>Indicates whether the partner has already displayed the billing context to the seller.</summary>
    [JsonProperty("billing_context_set")]
    public bool? BillingContextSet { get; set; }
}
