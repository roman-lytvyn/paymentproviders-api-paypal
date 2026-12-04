using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information used to pay using BLIK one-click flow.</summary>
public class BlikOneClickResponse
{
    /// <summary>The merchant generated, unique reference serving as a primary identifier for accounts connected between Blik and a merchant.</summary>
    [JsonProperty("consumer_reference")]
    public string? ConsumerReference { get; set; }
}
