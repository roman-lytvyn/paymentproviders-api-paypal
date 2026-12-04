namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the subscription.</summary>
public static class SubscriptionStatus
{
    /// <summary>The subscription is created but not yet approved by the buyer.</summary>
    public const string ApprovalPending = "APPROVAL_PENDING";

    /// <summary>The buyer has approved the subscription.</summary>
    public const string Approved = "APPROVED";

    /// <summary>The subscription is active.</summary>
    public const string Active = "ACTIVE";

    /// <summary>The subscription is suspended.</summary>
    public const string Suspended = "SUSPENDED";

    /// <summary>The subscription is cancelled.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>The subscription is expired.</summary>
    public const string Expired = "EXPIRED";
}
