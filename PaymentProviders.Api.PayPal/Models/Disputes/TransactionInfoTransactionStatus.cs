namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The transaction status.</summary>
public static class TransactionInfoTransactionStatus
{
    /// <summary>The transaction processing completed.</summary>
    public const string Completed = "COMPLETED";

    /// <summary>The items in the transaction are unclaimed. If they are not claimed within 30 days, the funds are returned to the sender.</summary>
    public const string Unclaimed = "UNCLAIMED";

    /// <summary>The transaction was denied.</summary>
    public const string Denied = "DENIED";

    /// <summary>The transaction failed.</summary>
    public const string Failed = "FAILED";

    /// <summary>The transaction is on hold.</summary>
    public const string Held = "HELD";

    /// <summary>The transaction is waiting to be processed.</summary>
    public const string Pending = "PENDING";

    /// <summary>The payment for the transaction was partially refunded.</summary>
    public const string PartiallyRefunded = "PARTIALLY_REFUNDED";

    /// <summary>The payment for the transaction was successfully refunded.</summary>
    public const string Refunded = "REFUNDED";

    /// <summary>The payment for the transaction was reversed due to a chargeback or other reversal type.</summary>
    public const string Reversed = "REVERSED";

    /// <summary>The transaction is cancelled.</summary>
    public const string Cancelled = "CANCELLED";
}
