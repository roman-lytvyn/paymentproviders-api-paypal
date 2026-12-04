namespace PaymentProviders.Api.PayPal.Models;

/// <summary>This enum defines what type of rule is associated with the invoice or recurring invoice.</summary>
public static class ConditionalRuleType
{
    /// <summary>A discount applied if the invoice is paid before a specified date or within a certain period after the issue date.</summary>
    public const string EarlyPaymentDiscount = "EARLY_PAYMENT_DISCOUNT";

    /// <summary>A rule to automatically cancel the invoice if it is not paid by a specified date or a certain period after the due date.</summary>
    public const string AutoCancel = "AUTO_CANCEL";
}
