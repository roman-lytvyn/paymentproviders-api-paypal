namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The pricing model for the billing cycle.</summary>
public static class PricingSchemePricingModel
{
    /// <summary>A fixed pricing scheme where the customer is charged a fixed amount.</summary>
    public const string Fixed = "FIXED";

    /// <summary>A variable pricing scheme where the customer is charged a variable amount.</summary>
    public const string Variable = "VARIABLE";

    /// <summary>A auto-reload pricing scheme where the customer is charged a fixed amount for reload.</summary>
    public const string AutoReload = "AUTO_RELOAD";
}
