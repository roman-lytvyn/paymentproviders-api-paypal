using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details of the billing agreement between the partner and a seller.</summary>
public class BillingAgreement
{
    /// <summary>The billing agreement description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The preference that customizes the billing experience of the customer.</summary>
    [JsonProperty("billing_experience_preference")]
    public BillingExperiencePreference? BillingExperiencePreference { get; set; }

    /// <summary>The custom data for the billing agreement.</summary>
    [JsonProperty("merchant_custom_data")]
    public string? MerchantCustomData { get; set; }

    /// <summary>The URL to which to redirect seller to accept the billing agreement.</summary>
    [JsonProperty("approval_url")]
    public string? ApprovalUrl { get; set; }

    /// <summary>The billing agreement token for the agreement.</summary>
    [JsonProperty("ec_token")]
    public string? EcToken { get; set; }
}
