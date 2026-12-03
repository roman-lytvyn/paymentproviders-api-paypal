using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Exchange rate details, specified as an object with the following parameters: base_amount quote_amount exchange_rate expiry_time rate_refresh_time fx_id.</summary>
public class RateDetail
{
    /// <summary>The amount that needs to be converted. If this parameter was not passed in the request, the value of base_amount is considered as 1 by default.</summary>
    [JsonProperty("base_amount")]
    public Money? BaseAmount { get; set; }

    /// <summary>The amount in desired currency after conversion.</summary>
    [JsonProperty("quote_amount")]
    public Money? QuoteAmount { get; set; }

    /// <summary>Conversion rate between the base and quote currencies. Includes markup if <c>markup_percent</c> is provided in the request.</summary>
    [JsonProperty("exchange_rate")]
    public string? ExchangeRate { get; set; }

    /// <summary>Unique identifier that links a quoted FX rate to an order. Must be passed in further API calls.</summary>
    [JsonProperty("fx_id")]
    public string? FxId { get; set; }

    /// <summary>The time until exchange_rate will be valid for settlement. It is represented in ISO 8601. The time is determined at the time of contract agreement.</summary>
    [JsonProperty("expiry_time")]
    public string? ExpiryTime { get; set; }

    /// <summary>The time at which new exchange rates will be available next for this currency pair. The frequency is determined at the time of contract agreement.</summary>
    [JsonProperty("rate_refresh_time")]
    public string? RateRefreshTime { get; set; }

    /// <summary>The time at which the exchange rate was last updated. The time is represented in ISO 8601.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }
}
