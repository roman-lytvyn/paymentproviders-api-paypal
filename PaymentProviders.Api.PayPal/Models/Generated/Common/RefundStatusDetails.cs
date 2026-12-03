using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details of the refund status.</summary>
public class RefundStatusDetails
{
    /// <summary>The reason why the refund has the <c>PENDING</c> or <c>FAILED</c> status.</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
