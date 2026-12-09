using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The currency and amount for a financial transaction, such as a balance or payment due.</summary>
public class Money
{
    /// <summary>The three-character ISO-4217 currency code that identifies the currency.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <summary>The value, which might be: An integer for currencies like <c>JPY</c> that are not typically fractional. A decimal fraction for currencies like <c>TND</c> that are subdivided into thousandths. For the required number of decimal places for a currency code, see Currency Codes.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
