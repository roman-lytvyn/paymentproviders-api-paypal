using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The name of a person.</summary>
public class PersonName
{
    /// <summary>The prefix, or title, to the party's name.</summary>
    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    /// <summary>When the party is a person, the party's given, or first, name.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>When the party is a person, the party's surname or family name. Also known as the last name. Required when the party is a person. Use also to store multiple surnames including the matronymic, or mother's, surname.</summary>
    [JsonProperty("surname")]
    public string? Surname { get; set; }

    /// <summary>When the party is a person, the party's middle name. Use also to store multiple middle names including the patronymic, or father's, middle name.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }

    /// <summary>The suffix for the party's name.</summary>
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    /// <summary>When the party is a person, the party's full name.</summary>
    [JsonProperty("full_name")]
    public string? FullName { get; set; }

    /// <summary>The orthography type based on the ISO 15924 names for scripts. Scipts are chosen based on most widely used writing systems.</summary>
    /// <seealso cref="Orthography"/>
    [JsonProperty("orthography")]
    public string? Orthography { get; set; }

    /// <summary>The type of name. Currently supported values are: <c>LEGAL</c>.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
