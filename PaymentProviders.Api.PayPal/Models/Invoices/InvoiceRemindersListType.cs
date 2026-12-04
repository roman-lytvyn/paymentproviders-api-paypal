namespace PaymentProviders.Api.PayPal.Models;

public static class InvoiceRemindersListType
{
    /// <summary>Represents the auto reminder configuration for invoices prior to their due date.</summary>
    public const string BeforeDue = "BEFORE_DUE";

    /// <summary>Represents the auto reminder configuration for invoices after their due date.</summary>
    public const string AfterDue = "AFTER_DUE";
}
