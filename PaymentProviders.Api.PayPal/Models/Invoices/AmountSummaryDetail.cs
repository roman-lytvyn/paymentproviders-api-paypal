using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice amount summary of item total, discount, tax total, and shipping.</summary>
public class AmountSummaryDetail
{
    /// <summary>The 3-character ISO-4217 currency code that identifies the currency.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <summary>The value, which might be: An integer for currencies like <c>JPY</c> that are not typically fractional. A decimal fraction for currencies like <c>TND</c> that are subdivided into thousandths. For the required number of decimal places for a currency code, see Currency Codes.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>The breakdown of the amount. Includes total item amount, total tax amount, custom amount, and shipping and discounts, if any.</summary>
    [JsonProperty("breakdown")]
    public InvoiceAmountWithBreakdown? Breakdown { get; set; }
}
