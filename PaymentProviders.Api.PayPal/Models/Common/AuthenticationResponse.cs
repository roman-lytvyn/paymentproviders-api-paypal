using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Results of Authentication such as 3D Secure.</summary>
public class AuthenticationResponse
{
    /// <summary>Liability shift indicator. The outcome of the issuer's authentication.</summary>
    /// <seealso cref="LiabilityShift"/>
    [JsonProperty("liability_shift")]
    public string? LiabilityShift { get; set; }

    /// <summary>Results of 3D Secure Authentication.</summary>
    [JsonProperty("three_d_secure")]
    public ThreeDSecureAuthenticationResponse? ThreeDSecure { get; set; }
}
