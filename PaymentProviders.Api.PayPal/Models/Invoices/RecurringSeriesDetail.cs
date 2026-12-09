using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The detailed information for a recurring invoice series, including payment terms and other configuration settings.</summary>
public class RecurringSeriesDetail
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

    /// <summary>The payment terms that define when payment is due for invoices in this series.</summary>
    [JsonProperty("payment_term")]
    public RecurringPaymentTerm? PaymentTerm { get; set; }

    /// <summary>Specifies the predefined tip options configured by the invoicer. These preset values are shown to customers at checkout as suggested tipping amounts, in addition to the option to enter a custom tip.</summary>
    [JsonProperty("tip_presets")]
    public List<TipPreset>? TipPresets { get; set; }
}
