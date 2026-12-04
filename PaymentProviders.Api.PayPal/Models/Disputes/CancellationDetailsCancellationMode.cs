namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates the mode used for order cancellation.</summary>
public static class CancellationDetailsCancellationMode
{
    /// <summary>Cancelled the billing agreement.</summary>
    public const string CancelledPaypalBillingAgreement = "CANCELLED_PAYPAL_BILLING_AGREEMENT";

    /// <summary>The item was cancelled on the merchant's website.</summary>
    public const string Website = "WEBSITE";

    /// <summary>The item was cancelled through either phone or fax.</summary>
    public const string Phone = "PHONE";

    /// <summary>The item was cancelled through either email or text message.</summary>
    public const string Email = "EMAIL";

    /// <summary>The item was cancelled via written communication.</summary>
    public const string Written = "WRITTEN";

    /// <summary>The item was cancelled in person.</summary>
    public const string InPerson = "IN_PERSON";
}
