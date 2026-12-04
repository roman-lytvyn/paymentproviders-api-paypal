using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment source definition. To be eligible to create subscription using debit or credit card, you will need to sign up here (https://www.paypal.com/bizsignup/entry/product/ppcp). Please note, its available only for non-3DS cards and for merchants in US and AU regions.</summary>
public class SubscriptionPaymentSource
{
    /// <summary>The payment card to use to fund a payment. Can be a credit or debit card.</summary>
    [JsonProperty("card")]
    public SubscriptionCardRequest? Card { get; set; }
}
