using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The Tokenized Payment Source representing a Request to Vault a Token.</summary>
public class TokenIdRequest
{
    /// <summary>The PayPal-generated ID for the token.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The tokenization method that generated the ID.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
