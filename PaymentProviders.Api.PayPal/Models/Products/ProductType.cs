namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The product type. Indicates whether the product is physical or digital goods, or a service.</summary>
public static class ProductType
{
    /// <summary>Physical goods</summary>
    public const string Physical = "PHYSICAL";

    /// <summary>For digital goods, the value must be set to DIGITAL to get the best rates. For more details, please contact your account manager.</summary>
    public const string Digital = "DIGITAL";

    /// <summary>Product representing a service. Example: Tech Support</summary>
    public const string Service = "SERVICE";
}
