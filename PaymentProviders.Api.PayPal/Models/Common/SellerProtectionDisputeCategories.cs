namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The condition that is covered for the transaction.</summary>
public static class SellerProtectionDisputeCategories
{
    /// <summary>The payer paid for an item that they did not receive.</summary>
    public const string ItemNotReceived = "ITEM_NOT_RECEIVED";

    /// <summary>The payer did not authorize the payment.</summary>
    public const string UnauthorizedTransaction = "UNAUTHORIZED_TRANSACTION";
}
