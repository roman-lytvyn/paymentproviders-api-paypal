using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Basic vault instruction specification that can be extended by specific payment sources that supports vaulting.</summary>
public class VaultInstructionBase
{
    /// <summary>Defines how and when the payment source gets vaulted.</summary>
    [JsonProperty("store_in_vault")]
    public string? StoreInVault { get; set; }
}
