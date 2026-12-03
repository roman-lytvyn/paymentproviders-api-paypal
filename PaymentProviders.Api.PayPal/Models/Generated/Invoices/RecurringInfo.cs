using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Comprehensive information about a recurring invoice series, including invoice details, participant information, line items, and amount calculations.</summary>
public class RecurringInfo
{
    /// <summary>The recurring series configuration details, including payment terms and scheduling information.</summary>
    [JsonProperty("detail")]
    public RecurringSeriesDetail? Detail { get; set; }

    /// <summary>The merchant or business information for the party issuing the recurring invoices. Includes business name, contact details (email, address, phone, fax), tax identification number, additional notes, and logo URL.</summary>
    [JsonProperty("invoicer")]
    public InvoicerInfo? Invoicer { get; set; }

    /// <summary>The primary recipient of the recurring invoices. Contains billing and shipping information including the recipient's name, email address, physical address, phone number, and preferred language.</summary>
    [JsonProperty("primary_recipients")]
    public List<RecipientInfo>? PrimaryRecipients { get; set; }

    /// <summary>Additional email addresses to receive carbon copy (CC) notifications when invoices in this series are sent.</summary>
    [JsonProperty("additional_recipients")]
    public List<string>? AdditionalRecipients { get; set; }

    /// <summary>The line items that will appear on each invoice in the recurring series. Each item includes product or service details, quantity, unit price, and any applicable discounts or taxes.</summary>
    [JsonProperty("items")]
    public List<InvoiceItem>? Items { get; set; }

    /// <summary>Configuration settings for invoices in this series. Defines whether partial payments are allowed, tip options, and whether tax is calculated before or after applying discounts.</summary>
    [JsonProperty("configuration")]
    public RecurringConfiguration? Configuration { get; set; }

    /// <summary>The calculated amount breakdown for each invoice in the series, including subtotal of all items, total discounts applied, tax amounts, and shipping costs. Note: Only invoice-level discount, shipping, and custom amounts are accepted. The rest of the fields are not mandatory and are ignored if set. They are automatically computed irrespective of the values set in the request.</summary>
    [JsonProperty("amount")]
    public AmountSummaryDetail? Amount { get; set; }
}
