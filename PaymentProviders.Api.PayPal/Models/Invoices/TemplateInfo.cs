using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template details. Includes invoicer business information, invoice recipients, items, and configuration.</summary>
public class TemplateInfo
{
    /// <summary>The template-related details. Includes notes, terms and conditions, memo, and attachments.</summary>
    [JsonProperty("detail")]
    public TemplateDetail? Detail { get; set; }

    /// <summary>The invoicer information. Includes business name, email, address, phone, fax, tax ID, additional notes, and logo URL.</summary>
    [JsonProperty("invoicer")]
    public InvoicerInfo? Invoicer { get; set; }

    /// <summary>The billing and shipping information. Includes name, email, address, phone, and language.</summary>
    [JsonProperty("primary_recipients")]
    public List<RecipientInfo>? PrimaryRecipients { get; set; }

    /// <summary>An array of one or more CC: emails to which notifications are sent. If you omit this parameter, a notification is sent to all CC: email addresses that are part of the invoice. Note: Valid values are email addresses in the <c>additional_recipients</c> value associated with the invoice.</summary>
    [JsonProperty("additional_recipients")]
    public List<string>? AdditionalRecipients { get; set; }

    /// <summary>An array of invoice line-item information.</summary>
    [JsonProperty("items")]
    public List<InvoiceItem>? Items { get; set; }

    /// <summary>The template configuration details. Includes tax information, tip, and partial payment.</summary>
    [JsonProperty("configuration")]
    public TemplateConfiguration? Configuration { get; set; }

    /// <summary>The invoice amount summary of item total, discount, tax total, and shipping.</summary>
    [JsonProperty("amount")]
    public AmountSummaryDetail? Amount { get; set; }

    /// <summary>The amount due for the invoice.</summary>
    [JsonProperty("due_amount")]
    public Money? DueAmount { get; set; }
}
