using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The portable international postal address. Maps to AddressValidationMetadata and HTML 5.1 Autofilling form controls: the autocomplete attribute.</summary>
public class AddressPortable
{
    /// <summary>The first line of the address, such as number and street, for example, <c>173 Drury Lane</c>. Needed for data entry, and Compliance and Risk checks. This field needs to pass the full address.</summary>
    [JsonProperty("address_line_1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the address, for example, a suite or apartment number.</summary>
    [JsonProperty("address_line_2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the address, if needed. Examples include a street complement for Brazil, direction text, such as <c>next to Walmart</c>, or a landmark in an Indian address.</summary>
    [JsonProperty("address_line_3")]
    public string? AddressLine3 { get; set; }

    /// <summary>The neighborhood, ward, or district. This is smaller than <c>admin_area_level_3</c> or <c>sub_locality</c>. Value is: The postal sorting code that is used in Guernsey and many French territories, such as French Guiana. The fine-grained administrative levels in China.</summary>
    [JsonProperty("admin_area_4")]
    public string? AdminArea4 { get; set; }

    /// <summary>The sub-locality, suburb, neighborhood, or district. This is smaller than <c>admin_area_level_2</c>. Value is: Brazil. Suburb, *bairro*, or neighborhood. India. Sub-locality or district. Street name information isn't always available, but a sub-locality or district can be a very small area.</summary>
    [JsonProperty("admin_area_3")]
    public string? AdminArea3 { get; set; }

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

    /// <summary>The non-portable additional address details include fine-grain address information for Compliance, Risk, and other scenarios. This isn't portable with common third-party and open source applications. This can include data that is redundant with core fields. For example, <c>address_portable.address_line_1</c> is usually a combination of <c>address_details.street_number</c>, <c>street_name</c>, and <c>street_type</c>.</summary>
    [JsonProperty("address_details")]
    public AddressPortableAddressDetails? AddressDetails { get; set; }
}
