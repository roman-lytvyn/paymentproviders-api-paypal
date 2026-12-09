using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Address request details.</summary>
public class SetupTokenResponsePaymentSourceCardBillingAddress
{
    /// <summary>The first line of the address, such as number and street, for example, <c>173 Drury Lane</c>. Needed for data entry, and Compliance and Risk checks. This field needs to pass the full address.</summary>
    [JsonProperty("address_line_1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the address, for example, a suite or apartment number.</summary>
    [JsonProperty("address_line_2")]
    public string? AddressLine2 { get; set; }

    /// <summary>A city, town, or village. Smaller than <c>admin_area_level_1</c>.</summary>
    [JsonProperty("admin_area_2")]
    public string? AdminArea2 { get; set; }

    /// <summary>The highest-level sub-division in a country, which is usually a province, state, or ISO-3166-2 subdivision. This data is formatted for postal delivery, for example, <c>CA</c> and not <c>California</c>. Value, by country, is: UK. A county. US. A state. Canada. A province. Japan. A prefecture. Switzerland. A *kanton*.</summary>
    [JsonProperty("admin_area_1")]
    public string? AdminArea1 { get; set; }

    /// <summary>The postal code, which is the ZIP code or equivalent. Typically required for countries with a postal code or an equivalent. See postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The 2-character ISO 3166-1 code that identifies the country or region. Note: The country code for Great Britain is <c>GB</c> and not <c>UK</c> as used in the top-level domain names for that country. Use the <c>C2</c> country code for China worldwide for comparable uncontrolled price (CUP) method, bank card, and cross-border transactions.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The resource ID of the address.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
