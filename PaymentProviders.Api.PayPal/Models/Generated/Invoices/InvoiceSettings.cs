using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The settings for the invoice.</summary>
public class InvoiceSettings
{
    /// <summary>The settings for the invoice items.</summary>
    [JsonProperty("invoice_item_settings")]
    public List<InvoiceItemSetting>? InvoiceItemSettings { get; set; }

    /// <summary>The settings for the invoice additional fields.</summary>
    [JsonProperty("invoice_additional_settings")]
    public List<InvoiceAdditionalSetting>? InvoiceAdditionalSettings { get; set; }

    /// <summary>The settings for the invoice policy and agreement fields.</summary>
    [JsonProperty("invoice_policy_and_agreement_settings")]
    public List<InvoicePolicyAndAgreementSetting>? InvoicePolicyAndAgreementSettings { get; set; }

    /// <summary>The settings for the invoice details fields.</summary>
    [JsonProperty("invoice_details_settings")]
    public List<InvoiceDetailsSetting>? InvoiceDetailsSettings { get; set; }
}
