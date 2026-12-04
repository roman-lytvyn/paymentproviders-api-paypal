using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The conditional rule associated with an invoice that defines automated actions or adjustments that apply to an invoice based on specific conditions, such as early payment discounts, or auto cancellation.</summary>
public class ConditionalRule
{
    /// <summary>The unique identifier for the conditional rule.</summary>
    [JsonProperty("conditional_rule_id")]
    public string? ConditionalRuleId { get; set; }

    /// <summary>The type of conditional rule applied to the invoice.</summary>
    /// <seealso cref="ConditionalRuleType"/>
    [JsonProperty("conditional_rule_type")]
    public string? ConditionalRuleType { get; set; }

    /// <summary>Represents the value of the conditional rule it can be a percentage or absolute value. In case of absolute value, which might be: An integer for currencies like <c>JPY</c> that are not typically fractional. A decimal fraction for currencies like <c>TND</c> that are subdivided into thousandths. For the required number of decimal places for a currency code, see Currency Codes.</summary>
    [JsonProperty("conditional_rule_value")]
    public string? ConditionalRuleValue { get; set; }

    /// <summary>The value type that indicates how the conditional rule value is applied. Use <c>PERCENT</c> for a percentage-based discount or <c>AMOUNT</c> for an absolute currency value.</summary>
    /// <seealso cref="ConditionalRuleValueType"/>
    [JsonProperty("conditional_rule_value_type")]
    public string? ConditionalRuleValueType { get; set; }

    /// <summary>The unique identifier for the stored discount that is created when an early payment discount rule is applied to an invoice.</summary>
    [JsonProperty("discount_id")]
    public string? DiscountId { get; set; }

    /// <summary>Represents the name of the stored discount.</summary>
    [JsonProperty("discount_name")]
    public string? DiscountName { get; set; }

    /// <summary>The expiry terms that define when a conditional rule on an invoice expires, including the expiry condition and the end date.</summary>
    [JsonProperty("rule_expiry_terms")]
    public RuleExpiryTerms? RuleExpiryTerms { get; set; }

    /// <summary>Indicates time of rule creation.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>Indicates time of rule update.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
