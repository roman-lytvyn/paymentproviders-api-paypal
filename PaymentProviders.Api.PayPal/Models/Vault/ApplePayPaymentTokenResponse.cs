using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A resource representing a response for Apple Pay.</summary>
public class ApplePayPaymentTokenResponse
{
    /// <summary>The payment card to be used to fund a payment. Can be a credit or debit card.</summary>
    [JsonProperty("card")]
    public ApplePayPaymentTokenResponseCard? Card { get; set; }
}
