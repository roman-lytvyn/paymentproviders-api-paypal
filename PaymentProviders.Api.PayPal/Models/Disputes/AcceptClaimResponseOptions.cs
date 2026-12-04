using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The allowed response options when the merchant is accepting the claim.</summary>
public class AcceptClaimResponseOptions
{
    /// <summary>The types of refund the merchant can provide the customer.</summary>
    /// <seealso cref="AcceptClaimType"/>
    [JsonProperty("accept_claim_types")]
    public List<string>? AcceptClaimTypes { get; set; }
}
