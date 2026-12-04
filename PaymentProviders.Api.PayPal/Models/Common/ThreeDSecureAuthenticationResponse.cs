using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Results of 3D Secure Authentication.</summary>
public class ThreeDSecureAuthenticationResponse
{
    /// <summary>The outcome of the issuer's authentication.</summary>
    /// <seealso cref="ParesStatus"/>
    [JsonProperty("authentication_status")]
    public string? AuthenticationStatus { get; set; }

    /// <summary>Status of authentication eligibility.</summary>
    /// <seealso cref="Enrolled"/>
    [JsonProperty("enrollment_status")]
    public string? EnrollmentStatus { get; set; }

    /// <summary>The externally received 3ds authentication id, to be returned in card detokenization response.</summary>
    [JsonProperty("authentication_id")]
    public string? AuthenticationId { get; set; }
}
