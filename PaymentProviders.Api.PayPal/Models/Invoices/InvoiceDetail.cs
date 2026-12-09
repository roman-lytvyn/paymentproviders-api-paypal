using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details of the invoice. Includes invoice number, date, payment terms, and audit metadata.</summary>
public class InvoiceDetail
{
    /// <summary>The reference data. Includes a Purchase Order (PO) number.</summary>
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    /// <summary>The 3-character ISO-4217 currency code that identifies the currency.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <summary>A note to the invoice recipient. Also appears on the invoice notification email.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The general terms of the invoice. Can include return or cancellation policy and other terms and conditions.</summary>
    [JsonProperty("terms_and_conditions")]
    public string? TermsAndConditions { get; set; }

    /// <summary>A private bookkeeping memo for the user.</summary>
    [JsonProperty("memo")]
    public string? Memo { get; set; }

    /// <summary>An array of PayPal IDs for the files that are attached to an invoice.</summary>
    [JsonProperty("attachments")]
    public List<FileReference>? Attachments { get; set; }

    /// <summary>Specifies the predefined tip options configured by the invoicer. These preset values are shown to customers at checkout as suggested tipping amounts, in addition to the option to enter a custom tip.</summary>
    [JsonProperty("tip_presets")]
    public List<TipPreset>? TipPresets { get; set; }

    /// <summary>Order details information.</summary>
    [JsonProperty("order_details")]
    public string? OrderDetails { get; set; }

    /// <summary>Project details information.</summary>
    [JsonProperty("project_details")]
    public string? ProjectDetails { get; set; }

    /// <summary>Service details information.</summary>
    [JsonProperty("service_details")]
    public string? ServiceDetails { get; set; }

    /// <summary>Payment terms information.</summary>
    [JsonProperty("payment_terms")]
    public string? PaymentTerms { get; set; }

    /// <summary>Return policy information.</summary>
    [JsonProperty("return_policy")]
    public string? ReturnPolicy { get; set; }

    /// <summary>Cancellation policy information.</summary>
    [JsonProperty("cancellation_policy")]
    public string? CancellationPolicy { get; set; }

    /// <summary>Service agreement information.</summary>
    [JsonProperty("service_agreement")]
    public string? ServiceAgreement { get; set; }

    /// <summary>The invoice number. If omitted, an auto-incremented number from the last number is used.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>The invoice date as specificed by the sender, in Internet date and time format. Only UTC is supported in response. For example, *yyyy*-*MM*-*dd*T*z*.</summary>
    [JsonProperty("invoice_date")]
    public string? InvoiceDate { get; set; }

    /// <summary>The payment due date for the invoice. Value is either but not both <c>term_type</c> or <c>due_date</c>.</summary>
    [JsonProperty("payment_term")]
    public InvoicePaymentTerm? PaymentTerm { get; set; }

    /// <summary>The audit metadata. Captures all invoicing actions on create, send, update, and cancel.</summary>
    [JsonProperty("metadata")]
    public Metadata? Metadata { get; set; }
}
