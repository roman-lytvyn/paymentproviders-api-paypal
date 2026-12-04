using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice configuration details. Includes partial payment, tip, and tax calculated after discount.</summary>
public class Configuration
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

    /// <summary>Indicates whether conditional pricing rules are applied to the invoice. If <c>true</c>, pricing rules (such as discounts or surcharges based on specific conditions) are applied. If <c>false</c>, no conditional pricing rules are applied.</summary>
    [JsonProperty("has_conditional_rule")]
    public bool? HasConditionalRule { get; set; }

    /// <summary>Indicates whether the item should be saved for future invoices.</summary>
    [JsonProperty("save_item_for_future")]
    public bool? SaveItemForFuture { get; set; }

    /// <summary>Indicates whether items tray should be shown for invoices or not. If <c>true</c>, additional fields containing items tray will be shown. If <c>false</c>, the items tray will be hidden.</summary>
    [JsonProperty("show_additional_item_fields")]
    public bool? ShowAdditionalItemFields { get; set; }

    /// <summary>Represents the user's preferred mode for creating discounts. Determines whether "One-time discount" or "Save for future invoices" is preselected when creating a new discount.</summary>
    /// <seealso cref="DiscountModePreference"/>
    [JsonProperty("discount_mode_preference")]
    public string? DiscountModePreference { get; set; }

    /// <summary>The theme configuration for the template. Defines the visual appearance of the invoice buyer experience and email when invoice is created using the template in UI. Note: Setting a theme on a template does not automatically carry over to invoices created using this template. To apply a theme to an invoice, set it directly on the invoice configuration.</summary>
    [JsonProperty("theme")]
    public ConfigurableTheme? Theme { get; set; }

    /// <summary>The template ID. The template determines the layout of the invoice. Includes which fields to show and hide. Note: This is an optional field. If you wish to customize the invoice layout using a specific template, provide a valid template ID here. You can either use an existing template ID or create a new template via the create template API and then use the newly created template's ID.</summary>
    [JsonProperty("template_id")]
    public string? TemplateId { get; set; }

    /// <summary>The payment method override configurations for the invoice. Defines which payment methods are enabled and any rules that control payment behavior. When provided during invoice creation or update, this array replaces any existing payment method override configuration for the invoice. Note: Payment method availability depends on the merchant's country, the buyer's country, and the invoice amount. Override configurations only take effect if the specified payment method is available for the invoice.</summary>
    [JsonProperty("payment_method_overrides")]
    public List<OverridePaymentMethodDetail>? PaymentMethodOverrides { get; set; }
}
