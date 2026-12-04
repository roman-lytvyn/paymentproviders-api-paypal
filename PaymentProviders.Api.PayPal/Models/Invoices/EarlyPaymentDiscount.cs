using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The early payment discount for the invoice. If the payer pays before the discount end date, the specified discount is applied.</summary>
public class EarlyPaymentDiscount
{
    /// <summary>The end date for the early payment discount, in Internet date and time format. For example, *yyyy*-*MM*-*dd*T*z*.</summary>
    [JsonProperty("discount_end_date")]
    public string? DiscountEndDate { get; set; }

    /// <summary>The early payment discount percentage value.</summary>
    [JsonProperty("percent")]
    public string? Percent { get; set; }

    /// <summary>The early payment discount amount value.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>Indicates whether the particular rule is applied or not.</summary>
    [JsonProperty("is_applied")]
    public bool? IsApplied { get; set; }
}
