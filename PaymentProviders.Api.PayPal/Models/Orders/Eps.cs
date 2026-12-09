using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information used to pay using eps.</summary>
public class Eps
{
    /// <summary>The name of the account holder associated with this payment method.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The two-character ISO 3166-1 country code.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The bank identification code (BIC).</summary>
    [JsonProperty("bic")]
    public string? Bic { get; set; }
}
