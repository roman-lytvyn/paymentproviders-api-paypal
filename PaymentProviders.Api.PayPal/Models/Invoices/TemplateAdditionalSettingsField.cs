namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The field names in the invoice template for additional sections, such as reference, attachments, or memo.</summary>
public static class TemplateAdditionalSettingsField
{
    /// <summary>The file attachments added to the invoice template.</summary>
    public const string Attachment = "ATTACHMENT";

    /// <summary>The internal memo in the invoice template that is visible only to the invoicer.</summary>
    public const string Memo = "MEMO";

    /// <summary>The reference number in the invoice template for tracking or correlation.</summary>
    public const string Reference = "REFERENCE";
}
