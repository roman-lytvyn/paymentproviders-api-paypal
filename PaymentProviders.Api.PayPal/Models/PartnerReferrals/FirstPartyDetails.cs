using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The integration details for PayPal first party REST endpoints.</summary>
public class FirstPartyDetails
{
    /// <summary>An array of features that partner can access, or use, in PayPal on behalf of the seller. The seller grants permission for these features to the partner.</summary>
    /// <seealso cref="RestEndpointFeaturesEnum"/>
    [JsonProperty("features")]
    public List<string>? Features { get; set; }

    /// <summary>S256 - The code verifier must be high-entropy cryptographic random string with a byte length of 43-128 range.</summary>
    [JsonProperty("seller_nonce")]
    public string? SellerNonce { get; set; }
}
