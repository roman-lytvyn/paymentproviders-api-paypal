using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The contact information of the user. Includes name and address.</summary>
public class ContactNameAddress
{
    /// <summary>Required. The business name of the party.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The orthography type based on the ISO 15924 names for scripts. Scipts are chosen based on most widely used writing systems.</summary>
    /// <seealso cref="Orthography"/>
    [JsonProperty("orthography")]
    public string? Orthography { get; set; }

    /// <summary>The first and Last name of the recipient.</summary>
    [JsonProperty("name")]
    public PersonName? Name { get; set; }

    /// <summary>The address of the recipient.</summary>
    [JsonProperty("address")]
    public AddressPortable? Address { get; set; }
}
