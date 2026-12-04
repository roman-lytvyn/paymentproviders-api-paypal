namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment term. Payment can be due upon receipt, a specified date, or in a set number of days.</summary>
public static class PaymentTermType
{
    /// <summary>The payment for the invoice is due upon receipt of the invoice.</summary>
    public const string DueOnReceipt = "DUE_ON_RECEIPT";

    /// <summary>The payment for the invoice is due on the date specified in the invoice.</summary>
    public const string DueOnDateSpecified = "DUE_ON_DATE_SPECIFIED";

    /// <summary>The payment for the invoice is due in 10 days.</summary>
    public const string Net10 = "NET_10";

    /// <summary>The payment for the invoice is due in 15 days.</summary>
    public const string Net15 = "NET_15";

    /// <summary>The payment for the invoice is due in 30 days.</summary>
    public const string Net30 = "NET_30";

    /// <summary>The payment for the invoice is due in 45 days.</summary>
    public const string Net45 = "NET_45";

    /// <summary>The payment for the invoice is due in 60 days.</summary>
    public const string Net60 = "NET_60";

    /// <summary>The payment for the invoice is due in 90 days.</summary>
    public const string Net90 = "NET_90";

    /// <summary>The invoice has no payment due date.</summary>
    public const string NoDueDate = "NO_DUE_DATE";
}
