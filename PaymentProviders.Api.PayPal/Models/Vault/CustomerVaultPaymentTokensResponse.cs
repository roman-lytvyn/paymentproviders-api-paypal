using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Collection of payment tokens saved for a given customer.</summary>
public class CustomerVaultPaymentTokensResponse
{
    /// <summary>Total number of items.</summary>
    [JsonProperty("total_items")]
    public long? TotalItems { get; set; }

    /// <summary>Total number of pages.</summary>
    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    /// <summary>This object defines a customer in your system. Use it to manage customer profiles, save payment methods and contact details.</summary>
    [JsonProperty("customer")]
    public CustomerVaultPaymentTokensResponseCustomer? Customer { get; set; }

    [JsonProperty("payment_tokens")]
    public List<PaymentTokenResponse>? PaymentTokens { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
