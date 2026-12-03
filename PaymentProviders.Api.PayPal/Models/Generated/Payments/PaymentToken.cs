using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Vaulted instrument for a payment-method.</summary>
public class PaymentToken
{
    /// <summary>The PayPal-generated ID for the vault token.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The vaulted payment method details.</summary>
    [JsonProperty("payment_source")]
    public PaymentTokenPaymentSource? PaymentSource { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
