namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of the auto reminder configuration.</summary>
public static class ReminderType
{
    /// <summary>Represents the auto reminder configuration for invoices prior to their due date.</summary>
    public const string BeforeDue = "BEFORE_DUE";

    /// <summary>Represents the auto reminder configuration for invoices after their due date.</summary>
    public const string AfterDue = "AFTER_DUE";
}
