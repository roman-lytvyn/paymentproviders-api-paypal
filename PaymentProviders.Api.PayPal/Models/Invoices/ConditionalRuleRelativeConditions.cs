namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Defines the time-based condition that triggers a conditional rule on a recurring invoice, expressed as a period relative to either the invoice issue date (for early payment discounts) or the invoice due date (for auto-cancellation).</summary>
public static class ConditionalRuleRelativeConditions
{
    /// <summary>The rule expires 3 days after the invoice issue date. Applicable for early payment discount rules.</summary>
    public const string ThreeDaysAfterIssueDate = "THREE_DAYS_AFTER_ISSUE_DATE";

    /// <summary>The rule expires 7 days after the invoice issue date. Applicable for early payment discount rules.</summary>
    public const string SevenDaysAfterIssueDate = "SEVEN_DAYS_AFTER_ISSUE_DATE";

    /// <summary>The rule expires 15 days after the invoice issue date. Applicable for early payment discount rules.</summary>
    public const string FifteenDaysAfterIssueDate = "FIFTEEN_DAYS_AFTER_ISSUE_DATE";

    /// <summary>The rule expires 30 days after the invoice issue date. Applicable for early payment discount rules.</summary>
    public const string ThirtyDaysAfterIssueDate = "THIRTY_DAYS_AFTER_ISSUE_DATE";

    /// <summary>The rule takes effect 1 day after the invoice due date. Applicable for auto-cancellation rules.</summary>
    public const string OneDayAfterDueDate = "ONE_DAY_AFTER_DUE_DATE";

    /// <summary>The rule takes effect 7 days after the invoice due date. Applicable for auto-cancellation rules.</summary>
    public const string SevenDaysAfterDueDate = "SEVEN_DAYS_AFTER_DUE_DATE";

    /// <summary>The rule takes effect 15 days after the invoice due date. Applicable for auto-cancellation rules.</summary>
    public const string FifteenDaysAfterDueDate = "FIFTEEN_DAYS_AFTER_DUE_DATE";

    /// <summary>The rule takes effect 30 days after the invoice due date. Applicable for auto-cancellation rules.</summary>
    public const string ThirtyDaysAfterDueDate = "THIRTY_DAYS_AFTER_DUE_DATE";
}
