using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with the use of this card.</summary>
public class SubscriptionCardAttributes
{
    /// <summary>The details about a customer in PayPal's system of record.</summary>
    [JsonProperty("customer")]
    public SubscriptionCardCustomer? Customer { get; set; }

    /// <summary>Instruction to vault the card based on the specified strategy.</summary>
    [JsonProperty("vault")]
    public VaultInstructionBase? Vault { get; set; }

    /// <summary>Instruction to optionally verify the card based on the specified strategy.</summary>
    [JsonProperty("verification")]
    public CardVerification? Verification { get; set; }
}
