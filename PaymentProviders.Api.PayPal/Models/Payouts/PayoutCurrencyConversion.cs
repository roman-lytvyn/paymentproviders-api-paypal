using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The currency conversion resource.</summary>
public class PayoutCurrencyConversion
{
    /// <summary>The amount that is converted from.</summary>
    [JsonProperty("from_amount")]
    public Currency? FromAmount { get; set; }

    /// <summary>The amount that is converted to.</summary>
    [JsonProperty("to_amount")]
    public Currency? ToAmount { get; set; }

    /// <summary>The exchange rate that is applied for this payout.</summary>
    [JsonProperty("exchange_rate")]
    public string? ExchangeRate { get; set; }
}
