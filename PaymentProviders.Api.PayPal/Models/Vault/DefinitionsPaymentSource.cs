using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment method to vault with the instrument details.</summary>
public class DefinitionsPaymentSource
{
    /// <summary>A Resource representing a request to vault a Card.</summary>
    [JsonProperty("card")]
    public DefinitionsPaymentSourceCard? Card { get; set; }

    /// <summary>The Tokenized Payment Source representing a Request to Vault a Token.</summary>
    [JsonProperty("token")]
    public TokenIdRequest? Token { get; set; }
}
