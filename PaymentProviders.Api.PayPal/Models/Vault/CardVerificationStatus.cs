namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Verification status of Card.</summary>
public static class CardVerificationStatus
{
    /// <summary>Card has been verified</summary>
    public const string Verified = "VERIFIED";

    /// <summary>Card verification has failed</summary>
    public const string Failed = "FAILED";
}
