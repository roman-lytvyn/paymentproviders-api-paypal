namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates if this is a <c>first</c> or <c>subsequent</c> payment using a stored payment source (also referred to as stored credential or card on file).</summary>
public static class StoredPaymentSourceUsageType
{
    /// <summary>Indicates the Initial/First payment with a payment_source that is intended to be stored upon successful processing of the payment.</summary>
    public const string First = "FIRST";

    /// <summary>Indicates a payment using a stored payment_source which has been successfully used previously for a payment.</summary>
    public const string Subsequent = "SUBSEQUENT";

    /// <summary>Indicates that PayPal will derive the value of <c>FIRST</c> or <c>SUBSEQUENT</c> based on data available to PayPal.</summary>
    public const string Derived = "DERIVED";
}
