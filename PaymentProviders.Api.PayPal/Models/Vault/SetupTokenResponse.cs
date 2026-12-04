using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Minimal representation of a cached setup token.</summary>
public class SetupTokenResponse
{
    /// <summary>The PayPal-generated ID for the vault token.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>This object defines a customer in your system. Use it to manage customer profiles, save payment methods and contact details.</summary>
    [JsonProperty("customer")]
    public SetupTokenResponseCustomer? Customer { get; set; }

    /// <summary>The status of the payment token.</summary>
    /// <seealso cref="PaymentTokenStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The setup payment method details.</summary>
    [JsonProperty("payment_source")]
    public SetupTokenResponsePaymentSource? PaymentSource { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
