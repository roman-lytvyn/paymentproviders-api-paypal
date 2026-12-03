using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Details of Agreed Refund between customer and merchant.</summary>
public class AgreedRefundDetails
{
    /// <summary>Indicates whether merchant has agreed to refund the buyer or not.</summary>
    [JsonProperty("merchant_agreed_refund")]
    public bool? MerchantAgreedRefund { get; set; }

    /// <summary>The date and time proposed by merchant to provide the refund, in Internet date and time format.</summary>
    [JsonProperty("merchant_agreed_refund_time")]
    public string? MerchantAgreedRefundTime { get; set; }
}
