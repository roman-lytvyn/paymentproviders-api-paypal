using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Request object for exchange rate quote.</summary>
public class QuoteItem
{
    /// <summary>The currency code of the base amount to be converted for the presentment and in which the final transaction amount needs to be settled into merchant PayPal business account. This could be your primary currency, or any other PayPal supported holding currency. You can find currency codes here.</summary>
    [JsonProperty("base_currency")]
    public string? BaseCurrency { get; set; }

    /// <summary>Product price in base currency. If not provided, PayPal returns only the exchange rate and does not calculate the <c>quote_amount</c>.</summary>
    [JsonProperty("base_amount")]
    public string? BaseAmount { get; set; }

    /// <summary>The currency code in which the conversion should take place using this API. This is the currency in which the transaction is performed, and the transaction amount gets converted into base currency.</summary>
    [JsonProperty("quote_currency")]
    public string? QuoteCurrency { get; set; }

    /// <summary>The percentage of the merchant or partner spread to be included as part of the exchange rate. markup_percent can range from 0 to 100.</summary>
    [JsonProperty("markup_percent")]
    public string? MarkupPercent { get; set; }

    /// <summary>Unique identifier that links a quoted FX rate to an order.</summary>
    [JsonProperty("fx_id")]
    public string? FxId { get; set; }
}
