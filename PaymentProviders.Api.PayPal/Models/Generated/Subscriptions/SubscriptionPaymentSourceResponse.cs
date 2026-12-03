using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment source used to fund the payment.</summary>
public class SubscriptionPaymentSourceResponse
{
    [JsonProperty("card")]
    public CardResponseWithBillingAddress? Card { get; set; }
}
