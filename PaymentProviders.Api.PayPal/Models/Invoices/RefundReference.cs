using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The reference to the refund payment detail.</summary>
public class RefundReference
{
    /// <summary>The ID of the refund of an invoice payment.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }
}
