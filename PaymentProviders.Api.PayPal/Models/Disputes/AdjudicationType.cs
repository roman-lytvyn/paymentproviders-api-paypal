namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of adjudication.</summary>
public static class AdjudicationType
{
    /// <summary>The decision is to deny the buyer for the dispute.</summary>
    public const string DenyBuyer = "DENY_BUYER";

    /// <summary>The decision is to payout to the buyer.</summary>
    public const string PayoutToBuyer = "PAYOUT_TO_BUYER";

    /// <summary>The decision is to payout to the seller if the seller was debited earlier.</summary>
    public const string PayoutToSeller = "PAYOUT_TO_SELLER";

    /// <summary>The decision is to charge the seller for the dispute if the seller was not debited already.</summary>
    public const string RecoverFromSeller = "RECOVER_FROM_SELLER";
}
