namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates whether the transaction is eligible for seller protection. For information, see PayPal Seller Protection for Merchants.</summary>
public static class SellerProtectionStatus
{
    /// <summary>Your PayPal balance remains intact if the customer claims that they did not receive an item or the account holder claims that they did not authorize the payment.</summary>
    public const string Eligible = "ELIGIBLE";

    /// <summary>Your PayPal balance remains intact if the customer claims that they did not receive an item.</summary>
    public const string PartiallyEligible = "PARTIALLY_ELIGIBLE";

    /// <summary>This transaction is not eligible for seller protection.</summary>
    public const string NotEligible = "NOT_ELIGIBLE";
}
