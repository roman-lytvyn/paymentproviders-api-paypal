using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Setup Token Request where the <c>source</c> defines the type of instrument to be stored.</summary>
public class SetupTokenRequest
{
    /// <summary>This object defines a customer in your system. Use it to manage customer profiles, save payment methods and contact details.</summary>
    [JsonProperty("customer")]
    public SetupTokenRequestCustomer? Customer { get; set; }

    /// <summary>The payment method to vault with the instrument details.</summary>
    [JsonProperty("payment_source")]
    public SetupTokenRequestPaymentSource? PaymentSource { get; set; }

    /// <summary>Insights API's session identifier used to track the shopper's analytics.</summary>
    [JsonProperty("shopper_session_id")]
    public dynamic? ShopperSessionId { get; set; }
}
