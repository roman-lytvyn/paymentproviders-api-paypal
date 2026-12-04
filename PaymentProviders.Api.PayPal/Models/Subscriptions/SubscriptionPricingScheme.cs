using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The pricing scheme details.</summary>
public class SubscriptionPricingScheme
{
    /// <summary>The version of the pricing scheme.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The fixed amount to charge for the subscription. The changes to fixed amount are applicable to both existing and future subscriptions. For existing subscriptions, payments within 10 days of price change are not affected.</summary>
    [JsonProperty("fixed_price")]
    public Money? FixedPrice { get; set; }

    /// <summary>The pricing model for tiered plan. The <c>tiers</c> parameter is required.</summary>
    /// <seealso cref="SubscriptionPricingSchemePricingModel"/>
    [JsonProperty("pricing_model")]
    public string? PricingModel { get; set; }

    /// <summary>An array of pricing tiers which are used for billing volume/tiered plans. pricing_model field has to be specified.</summary>
    [JsonProperty("tiers")]
    public List<PricingTier>? Tiers { get; set; }

    /// <summary>The date and time when this pricing scheme was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when this pricing scheme was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }
}
