using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Completes an capture payment for an order.</summary>
public class OrderCaptureRequest
{
    /// <summary>The payment source definition.</summary>
    [JsonProperty("payment_source")]
    public PaymentSource? PaymentSource { get; set; }
}
