using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The integration details for PayPal REST endpoints.</summary>
public class ThirdPartyDetails
{
    /// <summary>An array of features that partner can access, or use, in PayPal on behalf of the seller. The seller grants permission for these features to the partner.</summary>
    /// <seealso cref="RestEndpointFeaturesEnum"/>
    [JsonProperty("features")]
    public List<string>? Features { get; set; }

    /// <summary>Signup Mode to be used for sellers for third party integration.</summary>
    [JsonProperty("signup_mode")]
    public string? SignupMode { get; set; }

    /// <summary>The organization to which the account will belong in the partner’s hierarchy, as a path.</summary>
    [JsonProperty("organization")]
    public string? Organization { get; set; }
}
