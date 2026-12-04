using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for the failed payment of the subscription.</summary>
public class FailedPaymentDetails
{
    /// <summary>The failed payment amount.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The date and time when the failed payment was made, in Internet date and time format.</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }

    /// <summary>The reason code for the payment failure.</summary>
    /// <seealso cref="FailedPaymentDetailsReasonCode"/>
    [JsonProperty("reason_code")]
    public string? ReasonCode { get; set; }

    /// <summary>The time when the retry attempt for the failed payment occurs, in Internet date and time format.</summary>
    [JsonProperty("next_payment_retry_time")]
    public string? NextPaymentRetryTime { get; set; }
}
