using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The verify webhook signature response.</summary>
public class VerifyWebhookSignatureResponse
{
    /// <summary>The status of the signature verification.</summary>
    [JsonProperty("verification_status")]
    public string? VerificationStatus { get; set; }
}
