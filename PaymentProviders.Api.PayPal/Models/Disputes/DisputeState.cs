namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The user specific state of the dispute, could vary between parties during the dispute lifecycle.</summary>
public static class DisputeState
{
    /// <summary>The dispute is open.</summary>
    public const string OpenInquiries = "OPEN_INQUIRIES";

    /// <summary>The dispute is waiting for a response.</summary>
    public const string RequiredAction = "REQUIRED_ACTION";

    /// <summary>The dispute is waiting for a response from other party.</summary>
    public const string RequiredOtherPartyAction = "REQUIRED_OTHER_PARTY_ACTION";

    /// <summary>The dispute is under review with PayPal.</summary>
    public const string UnderPaypalReview = "UNDER_PAYPAL_REVIEW";

    /// <summary>The dispute can be appealed.</summary>
    public const string Appealable = "APPEALABLE";

    /// <summary>The dispute is resolved.</summary>
    public const string Resolved = "RESOLVED";
}
