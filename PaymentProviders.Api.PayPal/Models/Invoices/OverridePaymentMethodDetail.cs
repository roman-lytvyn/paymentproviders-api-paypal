using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details about a payment method override configured for the invoice via payment method overrides object.</summary>
public class OverridePaymentMethodDetail
{
    /// <summary>The payment method types that can be configured in the payment method overrides object for invoice payments. Note: To use <c>PAY_BY_BANK</c>, you must first complete the onboarding process. Visit the onboarding page to get started. Once onboarding is complete, you can configure <c>PAY_BY_BANK</c> as a payment method.</summary>
    /// <seealso cref="OverridePaymentMethodType"/>
    [JsonProperty("payment_method_type")]
    public string? PaymentMethodType { get; set; }

    /// <summary>Indicates whether the specified payment method is enabled for the invoice. When set to <c>true</c>, the payment method is available for the buyer to use. When set to <c>false</c>, the payment method is disabled.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>The list of payment method override rules applied to the invoice via payment method overrides object. Each rule defines a specific restriction or behavior for the payment method, such as making it the exclusive payment option when the invoice total exceeds a system-defined threshold.</summary>
    [JsonProperty("rules")]
    public List<OverridePaymentMethodRule>? Rules { get; set; }
}
