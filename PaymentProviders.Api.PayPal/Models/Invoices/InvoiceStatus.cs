namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the invoice.</summary>
public static class InvoiceStatus
{
    /// <summary>The invoice is in draft state. It is not yet sent to the payer.</summary>
    public const string Draft = "DRAFT";

    /// <summary>The invoice has been sent to the payer. The payment is awaited from the payer.</summary>
    public const string Sent = "SENT";

    /// <summary>The invoice is scheduled on a future date. It is not yet sent to the payer.</summary>
    public const string Scheduled = "SCHEDULED";

    /// <summary>The payer has paid for the invoice.</summary>
    public const string Paid = "PAID";

    /// <summary>The invoice is marked as paid by the invoicer.</summary>
    public const string MarkedAsPaid = "MARKED_AS_PAID";

    /// <summary>The invoice has been cancelled by the invoicer.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>The invoice has been refunded by the invoicer.</summary>
    public const string Refunded = "REFUNDED";

    /// <summary>The payer has partially paid for the invoice.</summary>
    public const string PartiallyPaid = "PARTIALLY_PAID";

    /// <summary>The invoice has been partially refunded by the invoicer.</summary>
    public const string PartiallyRefunded = "PARTIALLY_REFUNDED";

    /// <summary>The invoice is marked as refunded by the invoicer.</summary>
    public const string MarkedAsRefunded = "MARKED_AS_REFUNDED";

    /// <summary>The invoicer is yet to receive the payment from the payer for the invoice.</summary>
    public const string Unpaid = "UNPAID";

    /// <summary>The invoicer is yet to receive the payment for the invoice. It is under pending review.</summary>
    public const string PaymentPending = "PAYMENT_PENDING";

    /// <summary>The invoice was automatically cancelled because the payment was not received within the specified timeframe.</summary>
    public const string AutoCancelled = "AUTO_CANCELLED";

    /// <summary>The invoice has been paid through an external system or method outside of the standard PayPal payment flow. This status is set manually, indicating payment was received through other means.</summary>
    public const string PaidExternal = "PAID_EXTERNAL";

    /// <summary>The invoice has been refunded through an external system or method. This status indicates a refund was issued outside of the standard PayPal payment flow.</summary>
    public const string RefundedExternal = "REFUNDED_EXTERNAL";

    /// <summary>The invoice has been shared with the payer, typically via a link or other method. This status is used to track when an invoice has been distributed but not necessarily sent via PayPal.</summary>
    public const string Shared = "SHARED";
}
