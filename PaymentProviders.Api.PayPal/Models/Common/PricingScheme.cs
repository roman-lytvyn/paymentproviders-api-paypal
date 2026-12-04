using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The pricing scheme details.</summary>
public class PricingScheme
{
    /// <summary>The price the customer will be charged based on the pricing model</summary>
    [JsonProperty("price")]
    public Money? Price { get; set; }

    /// <summary>The pricing model for the billing cycle.</summary>
    /// <seealso cref="PricingSchemePricingModel"/>
    [JsonProperty("pricing_model")]
    public string? PricingModel { get; set; }

    /// <summary>The threshold amount on which the reload charge would be triggered. This will be associated with the account-balance where if the account-balance goes below this amount then customer would incur reload charge.</summary>
    [JsonProperty("reload_threshold_amount")]
    public Money? ReloadThresholdAmount { get; set; }
}
