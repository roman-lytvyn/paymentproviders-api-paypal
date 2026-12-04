namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates the type of the stored payment_source payment.</summary>
public static class StoredPaymentSourcePaymentType
{
    /// <summary>One Time payment such as online purchase or donation. (e.g. Checkout with one-click).</summary>
    public const string OneTime = "ONE_TIME";

    /// <summary>Payment which is part of a series of payments with fixed or variable amounts, following a fixed time interval. (e.g. Subscription payments).</summary>
    public const string Recurring = "RECURRING";

    /// <summary>Payment which is part of a series of payments that occur on a non-fixed schedule and/or have variable amounts. (e.g. Account Topup payments).</summary>
    public const string Unscheduled = "UNSCHEDULED";
}
