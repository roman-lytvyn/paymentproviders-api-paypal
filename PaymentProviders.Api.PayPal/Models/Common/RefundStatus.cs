namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the refund.</summary>
public static class RefundStatus
{
    /// <summary>The refund was cancelled.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>The refund could not be processed.</summary>
    public const string Failed = "FAILED";

    /// <summary>The refund is pending. For more information, see <c>status_details.reason</c>.</summary>
    public const string Pending = "PENDING";

    /// <summary>The funds for this transaction were debited to the customer's account.</summary>
    public const string Completed = "COMPLETED";
}
