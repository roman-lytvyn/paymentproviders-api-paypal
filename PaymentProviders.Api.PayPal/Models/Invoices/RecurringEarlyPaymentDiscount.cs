using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The early payment discount for a recurring invoice. Since a series has no fixed issue date or due date, the discount window is expressed as a condition relative to each occurrence's issue date rather than a single resolved calendar date.</summary>
public class RecurringEarlyPaymentDiscount
{
    /// <summary>The condition, relative to each occurrence's issue date, before which payment must be made to qualify for the discount.</summary>
    /// <seealso cref="ConditionalRuleRelativeConditions"/>
    [JsonProperty("condition")]
    public string? Condition { get; set; }

    /// <summary>The early payment discount percentage value.</summary>
    [JsonProperty("percent")]
    public string? Percent { get; set; }

    /// <summary>The early payment discount amount value.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }
}
