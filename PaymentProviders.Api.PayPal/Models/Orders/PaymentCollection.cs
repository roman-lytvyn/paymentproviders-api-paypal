using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The collection of payments, or transactions, for a purchase unit in an order. For example, authorized payments, captured payments, and refunds.</summary>
public class PaymentCollection
{
    /// <summary>An array of authorized payments for a purchase unit. A purchase unit can have zero or more authorized payments.</summary>
    [JsonProperty("authorizations")]
    public List<AuthorizationWithAdditionalData>? Authorizations { get; set; }

    /// <summary>An array of captured payments for a purchase unit. A purchase unit can have zero or more captured payments.</summary>
    [JsonProperty("captures")]
    public List<Capture>? Captures { get; set; }

    /// <summary>An array of refunds for a purchase unit. A purchase unit can have zero or more refunds.</summary>
    [JsonProperty("refunds")]
    public List<Refund>? Refunds { get; set; }
}
