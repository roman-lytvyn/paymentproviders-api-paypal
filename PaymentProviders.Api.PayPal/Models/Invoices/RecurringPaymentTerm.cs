using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment term of the recurring invoice. Payment can be due upon receipt, in a set number of days, or have no due date. Also includes the conditional rules (early payment discount, auto cancellation) associated with the recurring invoice.</summary>
public class RecurringPaymentTerm
{
    /// <summary>The payment term. Payment can be due upon receipt, a specified date, or in a set number of days.</summary>
    /// <seealso cref="PaymentTermType"/>
    [JsonProperty("term_type")]
    public string? TermType { get; set; }

    /// <summary>The conditional rules associated with the recurring invoice. Includes early payment discount and auto cancellation details, expressed relative to each occurrence rather than as a single resolved date since a series has no fixed issue date or due date.</summary>
    [JsonProperty("conditional_rules")]
    public RecurringPaymentTermConditionalRules? ConditionalRules { get; set; }
}
