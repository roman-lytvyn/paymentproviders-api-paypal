namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The outcome of the adjudication.</summary>
public static class AdjudicateAdjudicationOutcome
{
    /// <summary>Resolves the case in the customer's favor. Outcome is set to <c>RESOLVED_BUYER_FAVOR</c>.</summary>
    public const string BuyerFavor = "BUYER_FAVOR";

    /// <summary>Resolves the case in the merchant's favor. Outcome is set to <c>RESOLVED_SELLER_FAVOR</c>.</summary>
    public const string SellerFavor = "SELLER_FAVOR";
}
