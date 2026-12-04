using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The reference to the payment detail.</summary>
public class PaymentReference
{
    /// <summary>The ID for the invoice payment.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
