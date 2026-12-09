using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The currency and amount for a financial transaction, such as a balance or payment due.</summary>
public class Currency
{
    /// <summary>The three-character ISO-4217 currency code.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("currency")]
    public string? CurrencyValue { get; set; }

    /// <summary>The value, which might be: An integer for currencies like <c>JPY</c> that are not typically fractional. A decimal fraction for currencies like <c>TND</c> that are subdivided into thousandths. For the required number of decimal places for a currency code, see Currency codes - ISO 4217.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
