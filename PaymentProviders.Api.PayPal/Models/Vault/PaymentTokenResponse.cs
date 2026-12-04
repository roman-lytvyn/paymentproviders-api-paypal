using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Full representation of a saved payment token.</summary>
public class PaymentTokenResponse
{
    /// <summary>The PayPal-generated ID for the vault token.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Customer in merchant's or partner's system of records.</summary>
    [JsonProperty("customer")]
    public VaultCustomer? Customer { get; set; }

    /// <summary>The vaulted payment method details.</summary>
    [JsonProperty("payment_source")]
    public VaultPaymentSource? PaymentSource { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
