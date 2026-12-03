using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with the use of this card.</summary>
public class CardAttributesResponse
{
    /// <summary>The details about a saved Card payment source.</summary>
    [JsonProperty("vault")]
    public CardVaultResponse? Vault { get; set; }
}
