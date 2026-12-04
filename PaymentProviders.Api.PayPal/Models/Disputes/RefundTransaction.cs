using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The refund transaction details.</summary>
public class RefundTransaction
{
    /// <summary>The ID of the transaction for the refund or recovery.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The gross amount of the refund.</summary>
    [JsonProperty("gross_amount")]
    public Money? GrossAmount { get; set; }

    /// <summary>The date and time of the refund in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }
}
