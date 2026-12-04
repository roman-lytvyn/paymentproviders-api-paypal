using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The API caller can opt in to verify the card through PayPal offered verification services (e.g. Smart Dollar Auth, 3DS).</summary>
public class CardVerification
{
    /// <summary>The method used for card verification.</summary>
    /// <seealso cref="CardVerificationMethod"/>
    [JsonProperty("method")]
    public string? Method { get; set; }
}
