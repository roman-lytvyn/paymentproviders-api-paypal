using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The auto cancellation details for a recurring invoice. Since a series has no fixed issue date or due date, the cancellation trigger is expressed as a condition relative to each occurrence's due date rather than a single resolved calendar date.</summary>
public class RecurringAutoCancellation
{
    /// <summary>The condition, relative to each occurrence's due date, after which the invoice is automatically cancelled if it remains unpaid.</summary>
    /// <seealso cref="ConditionalRuleRelativeConditions"/>
    [JsonProperty("condition")]
    public string? Condition { get; set; }
}
