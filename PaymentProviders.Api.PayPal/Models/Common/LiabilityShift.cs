namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Liability shift indicator. The outcome of the issuer's authentication.</summary>
public static class LiabilityShift
{
    /// <summary>Liability is with the merchant.</summary>
    public const string No = "NO";

    /// <summary>Liability may shift to the card issuer.</summary>
    public const string Possible = "POSSIBLE";

    /// <summary>The authentication system is not available.</summary>
    public const string Unknown = "UNKNOWN";
}
