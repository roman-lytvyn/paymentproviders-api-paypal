namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of the history event.</summary>
public static class OfferHistoryEventType
{
    /// <summary>The merchant or customer proposed an offer.</summary>
    public const string Proposed = "PROPOSED";

    /// <summary>The merchant or customer accepted the offer.</summary>
    public const string Accepted = "ACCEPTED";

    /// <summary>The merchant or customer rejected the offer.</summary>
    public const string Denied = "DENIED";
}
