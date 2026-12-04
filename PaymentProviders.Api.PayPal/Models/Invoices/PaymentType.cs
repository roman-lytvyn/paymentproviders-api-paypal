namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment type. Can be PayPal or an external payment. Includes cash or a check.</summary>
public static class PaymentType
{
    /// <summary>The payment type is PayPal.</summary>
    public const string Paypal = "PAYPAL";

    /// <summary>The payment type is an external cash or a check payment.</summary>
    public const string External = "EXTERNAL";
}
