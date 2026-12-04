namespace PaymentProviders.Api.PayPal.Models;

/// <summary>This field indicates the status of PayPal's Checkout experience throughout the order lifecycle. The values reflect the current stage of the checkout process.</summary>
public static class PaypalWalletResponseExperienceStatus
{
    /// <summary>PayPal checkout process has not yet begun.</summary>
    public const string NotStarted = "NOT_STARTED";

    /// <summary>PayPal checkout initiated. User is on the checkout page for order review before approval.</summary>
    public const string InProgress = "IN_PROGRESS";

    /// <summary>PayPal checkout is canceled (by closing the checkout window or clicking cancel) before the order approval.</summary>
    public const string Canceled = "CANCELED";

    /// <summary>Order is approved. User has completed the checkout process.</summary>
    public const string Approved = "APPROVED";
}
