using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with apple pay.</summary>
public class ApplePayAttributes
{
    /// <summary>This object represents a merchant’s customer, allowing them to store contact details, and track all payments associated with the same customer.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    /// <summary>Base vaulting specification. The object can be extended for specific use cases within each payment_source that supports vaulting.</summary>
    [JsonProperty("vault")]
    public V3VaultInstructionBase? Vault { get; set; }
}
