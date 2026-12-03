using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for the last payment.</summary>
public class LastPaymentDetails
{
    /// <summary>The last payment amount.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The date and time when the last payment was made, in Internet date and time format.</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }
}
