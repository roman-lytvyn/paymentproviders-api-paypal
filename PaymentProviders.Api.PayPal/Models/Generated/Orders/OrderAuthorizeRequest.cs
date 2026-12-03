using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The authorization of an order request.</summary>
public class OrderAuthorizeRequest
{
    /// <summary>The source of payment for the order, which can be a token or a card. Use this object only if you have not redirected the user after order creation to approve the payment. In such cases, the user-selected payment method in the PayPal flow is implicitly used.</summary>
    [JsonProperty("payment_source")]
    public PaymentSource? PaymentSource { get; set; }
}
