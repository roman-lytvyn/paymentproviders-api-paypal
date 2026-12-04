using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The update pricing scheme request details.</summary>
public class UpdatePricingSchemeRequest
{
    /// <summary>The billing cycle sequence.</summary>
    [JsonProperty("billing_cycle_sequence")]
    public long? BillingCycleSequence { get; set; }

    /// <summary>The pricing scheme details.</summary>
    [JsonProperty("pricing_scheme")]
    public SubscriptionPricingScheme? PricingScheme { get; set; }
}
