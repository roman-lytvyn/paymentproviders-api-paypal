namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The channel where the customer created the dispute.</summary>
public static class DisputeChannel
{
    /// <summary>The customer contacts PayPal to file a dispute with the merchant.</summary>
    public const string Internal = "INTERNAL";

    /// <summary>The customer contacts their card issuer or bank to request a refund.</summary>
    public const string External = "EXTERNAL";

    /// <summary>Pre-chargeback alert when customer contacts their card issuer to request a refund.</summary>
    public const string Alert = "ALERT";
}
