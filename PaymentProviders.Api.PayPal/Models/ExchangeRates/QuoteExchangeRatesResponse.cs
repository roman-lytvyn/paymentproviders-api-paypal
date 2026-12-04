using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Response Object for quoting exchange rates.</summary>
public class QuoteExchangeRatesResponse
{
    /// <summary>Exchange rate details, specified as an array of object.</summary>
    [JsonProperty("exchange_rate_quotes")]
    public List<RateDetail>? ExchangeRateQuotes { get; set; }
}
