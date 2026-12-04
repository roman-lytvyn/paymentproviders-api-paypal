namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The usage type associated with a digital wallet payment token.</summary>
public static class VaultPaypalWalletResponseUsageType
{
    /// <summary>The PayPal Payment Token will be used for future transaction directly with a merchant.</summary>
    public const string Merchant = "MERCHANT";

    /// <summary>The PayPal Payment Token will be used for future transaction on a platform. A platform is typically a marketplace or a channel that a payer can purchase goods and services from multiple merchants.</summary>
    public const string Platform = "PLATFORM";
}
