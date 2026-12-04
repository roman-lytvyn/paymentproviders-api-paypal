using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details about a payment method override rule applied to the invoice via payment method overrides object.</summary>
public class OverridePaymentMethodRule
{
    /// <summary>The type of rule that can be applied to a payment method configured via payment method overrides object on an invoice. Each rule controls how a payment method behaves based on the invoice total. System-defined threshold limits by payment method: PAY_BY_BANK - $1000</summary>
    /// <seealso cref="OverridePaymentMethodRuleType"/>
    [JsonProperty("rule_type")]
    public string? RuleType { get; set; }

    /// <summary>The value associated with the payment method override rule. For the <c>EXCLUSIVE_ABOVE_AMOUNT_THRESHOLD</c> rule type, set this to <c>true</c> to enable the rule or <c>false</c> to disable it.</summary>
    [JsonProperty("rule_value")]
    public string? RuleValue { get; set; }
}
