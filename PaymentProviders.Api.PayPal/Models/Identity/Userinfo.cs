using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The OpenID Connect user profile information for standard claims. The details correspond to the scopes of the access token.</summary>
public class Userinfo
{
    /// <summary>The user ID of the user.</summary>
    [JsonProperty("user_id")]
    public string? UserId { get; set; }

    /// <summary>The subject ID for the end user at the issuer.</summary>
    [JsonProperty("sub")]
    public string? Sub { get; set; }

    /// <summary>The full name of the user.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The given, or first, name of the user.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>The surname or family name of the user. Also known as the last name. Use also to store multiple surnames including the matronymic, or mother's, surname.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>The middle name of the user. Use also to store multiple middle names including the patronymic, or father's, middle name.</summary>
    [JsonProperty("middle_name")]
    public string? MiddleName { get; set; }

    /// <summary>The URL of the profile picture of the user.</summary>
    [JsonProperty("picture")]
    public string? Picture { get; set; }

    /// <summary>The internationalized email address.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Indicates whether the user's email address is verified.</summary>
    [JsonProperty("email_verified")]
    public bool? EmailVerified { get; set; }

    /// <summary>The user's gender.</summary>
    [JsonProperty("gender")]
    public string? Gender { get; set; }

    /// <summary>The user's birthday, in <c>YYYY-MM-DD</c> format. See Internet date and time format. The year MAY be <c>0000</c>, which indicates its omission. To represent only the year, use <c>YYYY</c> format.</summary>
    [JsonProperty("birthdate")]
    public string? Birthdate { get; set; }

    /// <summary>The time zone of the user.</summary>
    [JsonProperty("zoneinfo")]
    public string? Zoneinfo { get; set; }

    /// <summary>The locale of the user.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The preferred telephone number of the user.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The preferred address of the user.</summary>
    [JsonProperty("address")]
    public IdentityAddress? Address { get; set; }

    /// <summary>Indicates whether the account is verified.</summary>
    [JsonProperty("verified_account")]
    public bool? VerifiedAccount { get; set; }

    /// <summary>The account type.</summary>
    /// <seealso cref="UserinfoAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>The account holder's age range.</summary>
    [JsonProperty("age_range")]
    public string? AgeRange { get; set; }
}
