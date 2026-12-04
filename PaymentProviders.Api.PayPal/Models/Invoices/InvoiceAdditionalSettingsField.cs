namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The field names for additional sections in the invoice.</summary>
public static class InvoiceAdditionalSettingsField
{
    /// <summary>The file attachments added to the invoice.</summary>
    public const string Attachment = "ATTACHMENT";

    /// <summary>The internal memo in the invoice that is visible only to the invoicer.</summary>
    public const string Memo = "MEMO";

    /// <summary>The reference number in the invoice for tracking or correlation.</summary>
    public const string Reference = "REFERENCE";
}
