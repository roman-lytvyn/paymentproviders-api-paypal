using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Payment Token Request where the <c>source</c> defines the type of instrument to be stored.</summary>
public class PaymentTokenRequest
{
    /// <summary>This object defines a customer in your system. Use it to manage customer profiles, save payment methods and contact details.</summary>
    [JsonProperty("customer")]
    public PaymentTokenRequestCustomer? Customer { get; set; }

    /// <summary>The payment method to vault with the instrument details.</summary>
    [JsonProperty("payment_source")]
    public DefinitionsPaymentSource? PaymentSource { get; set; }
}
