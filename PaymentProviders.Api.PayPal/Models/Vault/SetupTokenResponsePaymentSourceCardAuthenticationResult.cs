using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Results of Authentication such as 3D Secure.</summary>
public class SetupTokenResponsePaymentSourceCardAuthenticationResult
{
    /// <summary>Results of 3D Secure Authentication.</summary>
    [JsonProperty("three_d_secure")]
    public ThreeDSecureAuthenticationResponse? ThreeDSecure { get; set; }
}
