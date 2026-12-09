namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The ID type that identifies the payment receiver.</summary>
public static class PayoutRecipientType
{
    /// <summary>An unencrypted email. Value is a string of up to 127 single-byte characters.</summary>
    public const string Email = "EMAIL";

    /// <summary>An unencrypted phone number.</summary>
    public const string Phone = "PHONE";

    /// <summary>An encrypted PayPal account number.</summary>
    public const string PaypalId = "PAYPAL_ID";
}
