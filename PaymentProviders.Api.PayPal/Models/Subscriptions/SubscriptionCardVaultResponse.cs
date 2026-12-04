using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details about a saved Card payment source.</summary>
public class SubscriptionCardVaultResponse
{
    /// <summary>The PayPal-generated ID for the saved payment source.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The vault status.</summary>
    /// <seealso cref="SubscriptionCardVaultResponseStatus"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }

    /// <summary>The details about a customer in PayPal's system of record.</summary>
    [JsonProperty("customer")]
    public SubscriptionCardCustomer? Customer { get; set; }
}
