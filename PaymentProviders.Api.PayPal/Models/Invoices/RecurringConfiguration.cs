using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice configuration details. Includes partial payment, tip, and tax calculated after discount.</summary>
public class RecurringConfiguration
{
    /// <summary>Indicates whether the tax is calculated before or after a discount. If <c>false</c>, the tax is calculated before a discount. If <c>true</c>, the tax is calculated after a discount.</summary>
    [JsonProperty("tax_calculated_after_discount")]
    public bool? TaxCalculatedAfterDiscount { get; set; }

    /// <summary>Indicates whether the unit price includes tax.</summary>
    [JsonProperty("tax_inclusive")]
    public bool? TaxInclusive { get; set; }

    /// <summary>Indicates whether the invoice enables the customer to enter a tip amount during payment. If <c>true</c>, the invoice shows a tip amount field so that the customer can enter a tip amount. If <c>false</c>, the invoice does not show a tip amount field. Note: This feature is not available for users in <c>Hong Kong</c>, <c>Taiwan</c>, <c>India</c>, or <c>Japan</c>.</summary>
    [JsonProperty("allow_tip")]
    public bool? AllowTip { get; set; }

    /// <summary>The partial payment details. Includes the minimum amount that the invoicer expects from the payer.</summary>
    [JsonProperty("partial_payment")]
    public PartialPayment? PartialPayment { get; set; }

    /// <summary>The template ID. The template determines the layout of the invoice. You can either use an existing template ID or create a new template via the create template API and then use the newly created template's ID.</summary>
    [JsonProperty("template_id")]
    public string? TemplateId { get; set; }

    /// <summary>The payment method override configurations for the recurring invoice. Defines which payment methods are enabled and any rules that control payment behavior. When provided during series creation or update, this array replaces any existing payment method override configuration for the series. Note: Payment method availability depends on the merchant's country, the buyer's country, and the invoice amount. Override configurations only take effect if the specified payment method is available for the invoice.</summary>
    [JsonProperty("payment_method_overrides")]
    public List<OverridePaymentMethodDetail>? PaymentMethodOverrides { get; set; }

    /// <summary>The theme configuration that defines the visual appearance of the invoice's payer view page.</summary>
    [JsonProperty("theme")]
    public ConfigurableTheme? Theme { get; set; }
}
