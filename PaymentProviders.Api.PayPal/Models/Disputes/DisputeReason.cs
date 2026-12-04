namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The reason for the item-level dispute. For information about the required information for each dispute reason and associated evidence type, see dispute reasons.</summary>
public static class DisputeReason
{
    /// <summary>The customer did not receive the merchandise or service.</summary>
    public const string MerchandiseOrServiceNotReceived = "MERCHANDISE_OR_SERVICE_NOT_RECEIVED";

    /// <summary>The customer reports that the merchandise or service is not as described.</summary>
    public const string MerchandiseOrServiceNotAsDescribed = "MERCHANDISE_OR_SERVICE_NOT_AS_DESCRIBED";

    /// <summary>The customer did not authorize purchase of the merchandise or service.</summary>
    public const string Unauthorised = "UNAUTHORISED";

    /// <summary>The refund or credit was not processed for the customer.</summary>
    public const string CreditNotProcessed = "CREDIT_NOT_PROCESSED";

    /// <summary>The transaction was a duplicate.</summary>
    public const string DuplicateTransaction = "DUPLICATE_TRANSACTION";

    /// <summary>The customer was charged an incorrect amount.</summary>
    public const string IncorrectAmount = "INCORRECT_AMOUNT";

    /// <summary>The customer paid for the transaction through other means.</summary>
    public const string PaymentByOtherMeans = "PAYMENT_BY_OTHER_MEANS";

    /// <summary>The customer was being charged for a subscription or a recurring transaction that was canceled.</summary>
    public const string CanceledRecurringBilling = "CANCELED_RECURRING_BILLING";

    /// <summary>A problem occurred with the remittance.</summary>
    public const string ProblemWithRemittance = "PROBLEM_WITH_REMITTANCE";

    /// <summary>Other.</summary>
    public const string Other = "OTHER";
}
