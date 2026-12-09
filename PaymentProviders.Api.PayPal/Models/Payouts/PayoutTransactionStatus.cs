namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The item transaction status. Note: For <c>POST/v1/payments/payouts-item/{payout_item_id}/cancel</c>, the only possible <c>transaction_status</c> value is <c>RETURNED</c>.</summary>
public static class PayoutTransactionStatus
{
    /// <summary>Funds have been credited to the recipient’s account.</summary>
    public const string Success = "SUCCESS";

    /// <summary>This payout request has failed, so funds were not deducted from the sender’s account.</summary>
    public const string Failed = "FAILED";

    /// <summary>Payout request has been submitted and is being processed. Recipient will get the funds once the request is processed successfully, else the funds will be returned to you.</summary>
    public const string Pending = "PENDING";

    /// <summary>The recipient for this payout does not have a PayPal account. A link to sign up for a PayPal account was sent to the recipient. However, if the recipient does not claim this payout within 30 days, the funds are returned to your account.</summary>
    public const string Unclaimed = "UNCLAIMED";

    /// <summary>Funds have been returned to your account. This can be because the recipient has not claimed this payout, or you have cancelled the payout.</summary>
    public const string Returned = "RETURNED";

    /// <summary>This payout request is being reviewed and is on hold.</summary>
    public const string Onhold = "ONHOLD";

    /// <summary>This payout request has been blocked.</summary>
    public const string Blocked = "BLOCKED";

    /// <summary>Funds have been refunded back to your account. This is because the recipient(PayPal Business verified account) has issued a refund for the payout initiated by you.</summary>
    public const string Refunded = "REFUNDED";

    /// <summary>This payout request was reversed. This status is specific to web uploads.</summary>
    public const string Reversed = "REVERSED";
}
