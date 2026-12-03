using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The conditional rules associated with the payment term of the invoice. Includes early payment discount, late payment surcharge, and auto cancellation details.</summary>
public class PaymentTermConditionalRules
{
    /// <summary>The early payment discount for the invoice. If the payer pays before the discount end date, the specified discount is applied.</summary>
    [JsonProperty("early_payment_discount")]
    public EarlyPaymentDiscount? EarlyPaymentDiscount { get; set; }

    /// <summary>The auto cancellation details for the invoice. If the payer does not pay by the specified date, the invoice is automatically cancelled.</summary>
    [JsonProperty("auto_cancellation")]
    public AutoCancellation? AutoCancellation { get; set; }
}
