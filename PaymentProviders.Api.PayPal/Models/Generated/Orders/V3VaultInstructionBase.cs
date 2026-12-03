using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Base vaulting specification. The object can be extended for specific use cases within each payment_source that supports vaulting.</summary>
public class V3VaultInstructionBase
{
    /// <summary>Defines how and when the payment source gets vaulted.</summary>
    [JsonProperty("store_in_vault")]
    public string? StoreInVault { get; set; }
}
