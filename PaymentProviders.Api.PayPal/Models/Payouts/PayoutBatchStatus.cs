namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payouts status.</summary>
public static class PayoutBatchStatus
{
    /// <summary>Your payout requests were denied, so they were not processed. Check the error messages to see any steps necessary to fix these issues.</summary>
    public const string Denied = "DENIED";

    /// <summary>Your payout requests were received and will be processed soon.</summary>
    public const string Pending = "PENDING";

    /// <summary>Your payout requests were received and are now being processed.</summary>
    public const string Processing = "PROCESSING";

    /// <summary>Your payout batch was processed and completed. Check the status of each item for any holds or unclaimed transactions.</summary>
    public const string Success = "SUCCESS";

    /// <summary>The payouts file that was uploaded through the PayPal portal was cancelled by the sender.</summary>
    public const string Canceled = "CANCELED";
}
