using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class BusinessAddressDetail
{
    /// <summary>The first line of the address. For example, number or street. For example, <c>173 Drury Lane</c>. Required for data entry and compliance and risk checks. Must contain the full address.</summary>
    [JsonProperty("address_line_1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the address. For example, suite or apartment number.</summary>
    [JsonProperty("address_line_2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the address, if needed. For example, a street complement for Brazil, direction text, such as <c>next to Walmart</c>, or a landmark in an Indian address.</summary>
    [JsonProperty("address_line_3")]
    public string? AddressLine3 { get; set; }

    /// <summary>The neighborhood, ward, or district. Smaller than <c>admin_area_level_3</c> or <c>sub_locality</c>. Value is: The postal sorting code for Guernsey and many French territories, such as French Guiana. The fine-grained administrative levels in China.</summary>
    [JsonProperty("admin_area_4")]
    public string? AdminArea4 { get; set; }

    /// <summary>A sub-locality, suburb, neighborhood, or district. Smaller than <c>admin_area_level_2</c>. Value is: Brazil. Suburb, bairro, or neighborhood. India. Sub-locality or district. Street name information is not always available but a sub-locality or district can be a very small area.</summary>
    [JsonProperty("admin_area_3")]
    public string? AdminArea3 { get; set; }

    /// <summary>A city, town, or village. Smaller than <c>admin_area_level_1</c>.</summary>
    [JsonProperty("admin_area_2")]
    public string? AdminArea2 { get; set; }

    /// <summary>The highest level sub-division in a country, which is usually a province, state, or ISO-3166-2 subdivision. Format for postal delivery. For example, <c>CA</c> and not <c>California</c>. Value, by country, is: UK. A county. US. A state. Canada. A province. Japan. A prefecture. Switzerland. A kanton.</summary>
    [JsonProperty("admin_area_1")]
    public string? AdminArea1 { get; set; }

    /// <summary>The postal code, which is the zip code or equivalent. Typically required for countries with a postal code or an equivalent. See postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The two-character ISO 3166-1 code that identifies the country or region. Note: The country code for Great Britain is <c>GB</c> and not <c>UK</c> as used in the top-level domain names for that country. Use the <c>C2</c> country code for China worldwide for comparable uncontrolled price (CUP) method, bank card, and cross-border transactions.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The non-portable additional address details that are sometimes needed for compliance, risk, or other scenarios where fine-grain address information might be needed. Not portable with common third party and open source. Redundant with core fields. For example, <c>address_portable.address_line_1</c> is usually a combination of <c>address_details.street_number</c>, <c>street_name</c>, and <c>street_type</c>.</summary>
    [JsonProperty("address_details")]
    public AddressDetails? AddressDetails { get; set; }

    /// <summary>The address type under which this is classified. For example, shipping or dropoff.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
