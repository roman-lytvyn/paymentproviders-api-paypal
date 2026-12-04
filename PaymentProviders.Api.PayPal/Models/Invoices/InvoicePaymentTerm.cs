using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment term of the invoice. Payment can be due upon receipt, a specified date, or in a set number of days.</summary>
public class InvoicePaymentTerm
{
    /// <summary>The payment term. Payment can be due upon receipt, a specified date, or in a set number of days.</summary>
    /// <seealso cref="PaymentTermType"/>
    [JsonProperty("term_type")]
    public string? TermType { get; set; }

    /// <summary>The conditional rules associated with the payment term of the invoice. Includes early payment discount, late payment surcharge, and auto cancellation details.</summary>
    [JsonProperty("conditional_rules")]
    public PaymentTermConditionalRules? ConditionalRules { get; set; }

    /// <summary>The date when the invoice payment is due, in Internet date and time format. For example, *yyyy*-*MM*-*dd*T*z*.</summary>
    [JsonProperty("due_date")]
    public string? DueDate { get; set; }
}
