using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice search parameters.</summary>
public class SearchData
{
    /// <summary>Filters the search by the email address.</summary>
    [JsonProperty("recipient_email")]
    public string? RecipientEmail { get; set; }

    /// <summary>Filters the search by the recipient first name.</summary>
    [JsonProperty("recipient_first_name")]
    public string? RecipientFirstName { get; set; }

    /// <summary>Filters the search by the recipient last name.</summary>
    [JsonProperty("recipient_last_name")]
    public string? RecipientLastName { get; set; }

    /// <summary>Filters the search by the recipient business name.</summary>
    [JsonProperty("recipient_business_name")]
    public string? RecipientBusinessName { get; set; }

    /// <summary>Filters the search by the invoice number.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>An array of status values.</summary>
    /// <seealso cref="InvoiceStatus"/>
    [JsonProperty("status")]
    public List<string>? Status { get; set; }

    /// <summary>The reference data. Includes a Purchase Order (PO) number.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The 3-character ISO-4217 currency code that identifies the currency.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <summary>A private bookkeeping memo for the user.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>Filters the search by the total amount.</summary>
    [JsonProperty("total_amount_range")]
    public AmountRange? TotalAmountRange { get; set; }

    /// <summary>Filters the search by a date range for the invoice, in Internet date and time format.</summary>
    [JsonProperty("invoice_date_range")]
    public DateRange? InvoiceDateRange { get; set; }

    /// <summary>Filters the search by a due date range for the invoice, in Internet date and time format.</summary>
    [JsonProperty("due_date_range")]
    public DateRange? DueDateRange { get; set; }

    /// <summary>The date and time range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
    [JsonProperty("payment_date_range")]
    public DateTimeRange? PaymentDateRange { get; set; }

    /// <summary>Filters the search by a creation date range for the invoice, in Internet date and time format.</summary>
    [JsonProperty("creation_date_range")]
    public DateTimeRange? CreationDateRange { get; set; }

    /// <summary>Indicates whether to list merchant-archived invoices in the response. Value is: <c>true</c>. Response lists only merchant-archived invoices. <c>false</c>. Response lists only unarchived invoices. <c>null</c>. Response lists all invoices.</summary>
    [JsonProperty("archived")]
    public bool? Archived { get; set; }

    /// <summary>A CSV file of fields to return for the user, if available. Because the invoice object can be very large, field filtering is required. Valid collection fields are <c>items</c>, <c>payments</c>, <c>refunds</c>, <c>additional_recipients_info</c>, and <c>attachments</c>.</summary>
    [JsonProperty("fields")]
    public List<string>? Fields { get; set; }
}
