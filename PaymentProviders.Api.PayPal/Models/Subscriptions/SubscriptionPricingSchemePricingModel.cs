namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The pricing model for tiered plan. The <c>tiers</c> parameter is required.</summary>
public static class SubscriptionPricingSchemePricingModel
{
    /// <summary>A volume pricing model.</summary>
    public const string Volume = "VOLUME";

    /// <summary>A tiered pricing model.</summary>
    public const string Tiered = "TIERED";
}
