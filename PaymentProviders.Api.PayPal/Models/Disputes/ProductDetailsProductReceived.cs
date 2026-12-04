namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates whether the product was, or was not, received or returned.</summary>
public static class ProductDetailsProductReceived
{
    /// <summary>The product was received.</summary>
    public const string Yes = "YES";

    /// <summary>The product was not received.</summary>
    public const string No = "NO";

    /// <summary>The product was returned.</summary>
    public const string Returned = "RETURNED";
}
