using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details about a saved PayPal Wallet payment source.</summary>
public class PaypalWalletVaultResponse
{
    /// <summary>The PayPal-generated ID for the saved payment source.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The vault status.</summary>
    /// <seealso cref="PaypalWalletVaultResponseStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>This object represents a merchant’s customer, allowing them to store contact details, and track all payments associated with the same customer.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
