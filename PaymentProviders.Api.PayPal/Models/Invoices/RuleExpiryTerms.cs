using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The expiry terms that define when a conditional rule on an invoice expires, including the expiry condition and the end date.</summary>
public class RuleExpiryTerms
{
    /// <summary>Defines the time-based condition that triggers the application of this conditional rule. This is expressed as a period relative to either the invoice issue date (for early payment discounts) or the invoice due date (for auto-cancellation). If the value is 'SPECIFIC_DATE', the 'condition_rule_end_date' field must be provided to specify the exact date.</summary>
    /// <seealso cref="ConditionalRuleConditions"/>
    [JsonProperty("rule_expiry_condition")]
    public string? RuleExpiryCondition { get; set; }

    /// <summary>The calculated end date for the conditional rule based on the rule_expiry_condition. This date indicates when the rule will expire or take effect. Specified in Internet date and time format. Only UTC is supported in response. For example, <c>2025-03-12T00:00:00Z</c>.</summary>
    [JsonProperty("condition_rule_end_date")]
    public string? ConditionRuleEndDate { get; set; }
}
