using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with the use of this PayPal Wallet.</summary>
public class PaypalWalletAttributes
{
    /// <summary>The details about a customer in PayPal's system of record.</summary>
    [JsonProperty("customer")]
    public PaypalWalletCustomer? Customer { get; set; }

    /// <summary>Attributes used to provide the instructions during vaulting of the PayPal Wallet.</summary>
    [JsonProperty("vault")]
    public VaultPaypalWalletBase? Vault { get; set; }
}
