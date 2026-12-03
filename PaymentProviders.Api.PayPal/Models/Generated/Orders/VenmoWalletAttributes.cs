using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with the use of this Venmo Wallet.</summary>
public class VenmoWalletAttributes
{
    /// <summary>This object represents a merchant’s customer, allowing them to store contact details, and track all payments associated with the same customer.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    /// <summary>Attributes used to provide the instructions during vaulting of the Venmo Wallet.</summary>
    [JsonProperty("vault")]
    public VaultVenmoWalletBase? Vault { get; set; }
}
