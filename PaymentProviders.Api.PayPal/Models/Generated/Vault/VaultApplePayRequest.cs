using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A resource representing a request to vault Apple Pay.</summary>
public class VaultApplePayRequest
{
    /// <summary>Encrypted Apple Pay token, containing card information. This token would be base64 encoded.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>The payment card to be used to fund a payment. Can be a credit or debit card.</summary>
    [JsonProperty("card")]
    public ApplePayRequestCard? Card { get; set; }
}
