using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information needed to pay using Trustly.</summary>
public class Trustly
{
    /// <summary>The name of the account holder associated with this payment method.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The two-character ISO 3166-1 country code.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The email address of the account holder associated with this payment method.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The bank identification code (BIC).</summary>
    [JsonProperty("bic")]
    public string? Bic { get; set; }

    /// <summary>The last characters of the IBAN used to pay.</summary>
    [JsonProperty("iban_last_chars")]
    public string? IbanLastChars { get; set; }
}
