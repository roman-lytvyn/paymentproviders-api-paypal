using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with the use of Apple Pay.</summary>
public class ApplePayAttributesResponse
{
    /// <summary>The details about a saved payment source.</summary>
    [JsonProperty("vault")]
    public VaultResponse? Vault { get; set; }
}
