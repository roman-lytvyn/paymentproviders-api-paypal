using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Representation of card details as received in the request.</summary>
public class CardFromRequest
{
    /// <summary>The card expiration year and month, in Internet date format.</summary>
    [JsonProperty("expiry")]
    public string? Expiry { get; set; }

    /// <summary>The last digits of the payment card.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }
}
