namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the captured payment.</summary>
public static class TransactionStatus
{
    /// <summary>The funds for this captured payment were credited to the payee's PayPal account.</summary>
    public const string Completed = "COMPLETED";

    /// <summary>The funds could not be captured.</summary>
    public const string Declined = "DECLINED";

    /// <summary>An amount less than this captured payment's amount was partially refunded to the payer.</summary>
    public const string PartiallyRefunded = "PARTIALLY_REFUNDED";

    /// <summary>The funds for this captured payment was not yet credited to the payee's PayPal account. For more information, see <c>status.details</c>.</summary>
    public const string Pending = "PENDING";

    /// <summary>An amount greater than or equal to this captured payment's amount was refunded to the payer.</summary>
    public const string Refunded = "REFUNDED";

    /// <summary>There was an error while capturing payment.</summary>
    public const string Failed = "FAILED";
}
