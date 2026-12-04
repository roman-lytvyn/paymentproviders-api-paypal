using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The processor response information for payment requests, such as direct credit card transactions.</summary>
public class ProcessorResponse
{
    /// <summary>The address verification code for Visa, Discover, Mastercard, or American Express transactions.</summary>
    /// <seealso cref="ProcessorResponseAvsCode"/>
    [JsonProperty("avs_code")]
    public string? AvsCode { get; set; }

    /// <summary>The card verification value code for for Visa, Discover, Mastercard, or American Express.</summary>
    /// <seealso cref="ProcessorResponseCvvCode"/>
    [JsonProperty("cvv_code")]
    public string? CvvCode { get; set; }

    /// <summary>Processor response code for the non-PayPal payment processor errors.</summary>
    /// <seealso cref="ProcessorResponseResponseCode"/>
    [JsonProperty("response_code")]
    public string? ResponseCode { get; set; }

    /// <summary>The declined payment transactions might have payment advice codes. The card networks, like Visa and Mastercard, return payment advice codes.</summary>
    /// <seealso cref="ProcessorResponsePaymentAdviceCode"/>
    [JsonProperty("payment_advice_code")]
    public string? PaymentAdviceCode { get; set; }
}
