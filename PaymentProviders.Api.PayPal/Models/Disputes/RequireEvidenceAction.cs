namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The action. Indicates whether the state change enables the customer or merchant to submit evidence.</summary>
public static class RequireEvidenceAction
{
    /// <summary>Changes the status of the dispute to <c>WAITING_FOR_BUYER_RESPONSE</c>.</summary>
    public const string BuyerEvidence = "BUYER_EVIDENCE";

    /// <summary>Changes the status of the dispute to <c>WAITING_FOR_SELLER_RESPONSE</c>.</summary>
    public const string SellerEvidence = "SELLER_EVIDENCE";
}
