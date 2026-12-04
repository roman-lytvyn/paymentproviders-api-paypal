using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Crypto account holder name.</summary>
public class CryptoAccountHolderName
{
    /// <summary>The prefix, or title, to the account holder's name.</summary>
    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    /// <summary>When the account holder is a person, the account holder's given, or first, name.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>When the account holder is a person, the account holder's surname or family name. Also known as the last name. Required when the account holder is a person. Use also to store multiple surnames including the matronymic, or mother's, surname.</summary>
    [JsonProperty("surname")]
    public string? Surname { get; set; }

    /// <summary>When the account holder is a person, the account holder's middle name. Use also to store multiple middle names including the patronymic, or father's, middle name.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }
}
