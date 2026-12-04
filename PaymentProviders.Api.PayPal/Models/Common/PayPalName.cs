using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The name of the party.</summary>
public class PayPalName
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

    /// <summary>DEPRECATED. The party's alternate name. Can be a business name, nickname, or any other name that cannot be split into first, last name. Required when the party is a business.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("alternate_full_name")]
    public string? AlternateFullName { get; set; }
}
