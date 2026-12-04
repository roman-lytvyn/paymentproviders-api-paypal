using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice details which includes all information of the invoice like items, billing information.</summary>
public class Invoice
{
    /// <summary>The ID of the invoice.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The parent ID to an invoice that defines the group invoice to which the invoice is related.</summary>
    [JsonProperty("parent_id")]
    public string? ParentId { get; set; }

    /// <summary>The status of the invoice.</summary>
    /// <seealso cref="InvoiceStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The details of the invoice. Includes invoice number, date, payment terms, and audit metadata.</summary>
    [JsonProperty("detail")]
    public InvoiceDetail? Detail { get; set; }

    /// <summary>The invoicer information. Includes the business name, email, address, phone, fax, tax ID, additional notes, and logo URL.</summary>
    [JsonProperty("invoicer")]
    public InvoicerInfo? Invoicer { get; set; }

    /// <summary>The billing and shipping information. Includes name, email, address, phone and language.</summary>
    [JsonProperty("primary_recipients")]
    public List<RecipientInfo>? PrimaryRecipients { get; set; }

    /// <summary>An array of one or more CC: emails to which notifications are sent. If you omit this parameter, a notification is sent to all CC: email addresses that are part of the invoice. Note: Valid values are email addresses in the <c>additional_recipients</c> value associated with the invoice.</summary>
    [JsonProperty("additional_recipients")]
    public List<string>? AdditionalRecipients { get; set; }

    /// <summary>An array of invoice line item information.</summary>
    [JsonProperty("items")]
    public List<InvoiceItem>? Items { get; set; }

    /// <summary>The invoice configuration details. Includes partial payment, tip, and tax calculated after discount.</summary>
    [JsonProperty("configuration")]
    public Configuration? Configuration { get; set; }

    /// <summary>The invoice amount summary of item total, discount, tax total, and shipping.</summary>
    [JsonProperty("amount")]
    public AmountSummaryDetail? Amount { get; set; }

    /// <summary>The settings for the invoice.</summary>
    [JsonProperty("settings")]
    public InvoiceSettings? Settings { get; set; }

    /// <summary>The due amount, which is the balance amount outstanding after payments.</summary>
    [JsonProperty("due_amount")]
    public Money? DueAmount { get; set; }

    /// <summary>The amount paid by the payer as gratuity to the invoicer.</summary>
    [JsonProperty("gratuity")]
    public Money? Gratuity { get; set; }

    /// <summary>An array of payments registered against the invoice.</summary>
    [JsonProperty("payments")]
    public Payments? Payments { get; set; }

    /// <summary>The effective total amount of the invoice after applying conditional rules. The conditional rules include early payment discount, late payment surcharge, and auto cancellation details.</summary>
    [JsonProperty("effective_invoice_total")]
    public Money? EffectiveInvoiceTotal { get; set; }

    /// <summary>The effective due amount of the invoice after applying conditional rules. The conditional rules include early payment discount, late payment surcharge, and auto cancellation details.</summary>
    [JsonProperty("effective_due_amount")]
    public Money? EffectiveDueAmount { get; set; }

    /// <summary>The invoicing refund details. Includes the refund type, date, amount, and method.</summary>
    [JsonProperty("refunds")]
    public Refunds? Refunds { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
