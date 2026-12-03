using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The conditional rules associated with the recurring invoice. Includes early payment discount and auto cancellation details, expressed relative to each occurrence rather than as a single resolved date since a series has no fixed issue date or due date.</summary>
public class RecurringPaymentTermConditionalRules
{
    /// <summary>The early payment discount for a recurring invoice. Since a series has no fixed issue date or due date, the discount window is expressed as a condition relative to each occurrence's issue date rather than a single resolved calendar date.</summary>
    [JsonProperty("early_payment_discount")]
    public RecurringEarlyPaymentDiscount? EarlyPaymentDiscount { get; set; }

    /// <summary>The auto cancellation details for a recurring invoice. Since a series has no fixed issue date or due date, the cancellation trigger is expressed as a condition relative to each occurrence's due date rather than a single resolved calendar date.</summary>
    [JsonProperty("auto_cancellation")]
    public RecurringAutoCancellation? AutoCancellation { get; set; }
}
