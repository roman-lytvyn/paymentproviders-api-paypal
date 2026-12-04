namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The overall status of the dispute, constant for all the parties involved at anytime during the dispute lifecycle.</summary>
public static class DisputeInfoStatus
{
    /// <summary>The dispute is open.</summary>
    public const string Open = "OPEN";

    /// <summary>The dispute is waiting for a response from the customer.</summary>
    public const string WaitingForBuyerResponse = "WAITING_FOR_BUYER_RESPONSE";

    /// <summary>The dispute is waiting for a response from the merchant.</summary>
    public const string WaitingForSellerResponse = "WAITING_FOR_SELLER_RESPONSE";

    /// <summary>The dispute is under review with PayPal.</summary>
    public const string UnderReview = "UNDER_REVIEW";

    /// <summary>The dispute is resolved.</summary>
    public const string Resolved = "RESOLVED";

    /// <summary>The default status if the dispute does not have one of the other statuses.</summary>
    public const string Other = "OTHER";
}
