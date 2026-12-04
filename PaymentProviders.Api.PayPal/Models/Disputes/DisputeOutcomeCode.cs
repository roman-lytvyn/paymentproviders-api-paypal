namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The outcome of a resolved dispute.</summary>
public static class DisputeOutcomeCode
{
    /// <summary>The dispute was resolved in the customer's favor.</summary>
    public const string ResolvedBuyerFavour = "RESOLVED_BUYER_FAVOUR";

    /// <summary>The dispute was resolved in the merchant's favor.</summary>
    public const string ResolvedSellerFavour = "RESOLVED_SELLER_FAVOUR";

    /// <summary>PayPal provided the merchant or customer with protection and the case is resolved.</summary>
    public const string ResolvedWithPayout = "RESOLVED_WITH_PAYOUT";

    /// <summary>The customer canceled the dispute.</summary>
    public const string CanceledByBuyer = "CANCELED_BY_BUYER";

    /// <summary>DEPRECATED. PayPal accepted the dispute.</summary>
    public const string Accepted = "ACCEPTED";

    /// <summary>DEPRECATED. PayPal denied the dispute.</summary>
    public const string Denied = "DENIED";

    /// <summary>A dispute was created for the same transaction ID, and the previous dispute was closed without any decision.</summary>
    public const string None = "NONE";
}
