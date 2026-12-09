using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A Resource representing a request to vault a ACH Debit.</summary>
public class AchDebitRequest
{
    /// <summary>The API caller can specify the verification intent when vaulting ACH.</summary>
    [JsonProperty("verification_intent")]
    public dynamic? VerificationIntent { get; set; }

    /// <summary>The API caller can specify the verification method when vaulting ACH.</summary>
    [JsonProperty("verification")]
    public dynamic? Verification { get; set; }
}
