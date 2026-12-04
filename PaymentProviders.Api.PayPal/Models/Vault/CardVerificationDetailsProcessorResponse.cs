using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The processor response information for payment requests, such as direct credit card transactions.</summary>
public class CardVerificationDetailsProcessorResponse
{
    /// <summary>The address verification code for Visa, Discover, Mastercard, or American Express transactions.</summary>
    /// <seealso cref="CardVerificationDetailsProcessorResponseAvsCode"/>
    [JsonProperty("avs_code")]
    public string? AvsCode { get; set; }

    /// <summary>The card verification value code for for Visa, Discover, Mastercard, or American Express.</summary>
    /// <seealso cref="CardVerificationDetailsProcessorResponseCvvCode"/>
    [JsonProperty("cvv_code")]
    public string? CvvCode { get; set; }
}
