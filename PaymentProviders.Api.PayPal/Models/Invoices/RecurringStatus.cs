namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The lifecycle status of a recurring invoice series. Determines the operational state and whether invoices are actively being generated.</summary>
public static class RecurringStatus
{
    /// <summary>The recurring series is in draft state. No invoices are generated or sent until the series is activated. The series configuration can be edited while in draft status.</summary>
    public const string Draft = "DRAFT";

    /// <summary>The recurring series is active and operational. Invoices are automatically generated and sent to recipients according to the configured schedule and payment plan.</summary>
    public const string Active = "ACTIVE";

    /// <summary>The recurring series has been canceled and is no longer active. No additional invoices will be generated or sent. This action is typically irreversible.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>The recurring series has reached its scheduled end date or maximum number of invoices and is now expired. No additional invoices will be generated or sent.</summary>
    public const string Expired = "EXPIRED";
}
