using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The exchange rate that determines the amount to convert from one currency to another currency.</summary>
public class ExchangeRate
{
    /// <summary>The source currency from which to convert an amount.</summary>
    [JsonProperty("source_currency")]
    public string? SourceCurrency { get; set; }

    /// <summary>The target currency to which to convert an amount.</summary>
    [JsonProperty("target_currency")]
    public string? TargetCurrency { get; set; }

    /// <summary>The target currency amount. Equivalent to one unit of the source currency. Formatted as integer or decimal value with one to 15 digits to the right of the decimal point.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
