using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with the use of a Venmo Wallet.</summary>
public class VenmoWalletAttributesResponse
{
    /// <summary>The details about a saved venmo payment source.</summary>
    [JsonProperty("vault")]
    public VenmoVaultResponse? Vault { get; set; }
}
