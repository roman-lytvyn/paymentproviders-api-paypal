using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A simple postal address with coarse-grained fields. Do not use for an international address. Use for backward compatibility only. Does not contain phone.</summary>
public class Address
{
    /// <summary>The first line of the address. For example, number or street.</summary>
    [JsonProperty("line1")]
    public string? Line1 { get; set; }

    /// <summary>The second line of the address. For example, suite or apartment number.</summary>
    [JsonProperty("line2")]
    public string? Line2 { get; set; }

    /// <summary>The city name.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>The code for a US state or the equivalent for other countries. Required for transactions if the address is in one of these countries: Argentina, Brazil, Canada, China, India, Italy, Japan, Mexico, Thailand, or United States. Maximum length is 40 single-byte characters.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The two-character ISO 3166-1 code that identifies the country or region. Note: The country code for Great Britain is <c>GB</c> and not <c>UK</c> as used in the top-level domain names for that country. Use the <c>C2</c> country code for China worldwide for comparable uncontrolled price (CUP) method, bank card, and cross-border transactions.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The postal code, which is the zip code or equivalent. Typically required for countries with a postal code or an equivalent. See postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }
}
