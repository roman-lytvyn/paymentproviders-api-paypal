using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information needed to pay using Google Pay.</summary>
public class GooglePayRequest
{
    /// <summary>Name on the account holder associated with Google Pay.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The email address of the account holder associated with Google Pay.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number of account holder, in its canonical international E.164 numbering plan format. Supports only the <c>national_number</c> property.</summary>
    [JsonProperty("phone_number")]
    public PhoneNumber? PhoneNumber { get; set; }

    /// <summary>The payment card information.</summary>
    [JsonProperty("card")]
    public GooglePayCard? Card { get; set; }

    /// <summary>The decrypted payload details for the Google Pay token.</summary>
    [JsonProperty("decrypted_token")]
    public GooglePayDecryptedTokenData? DecryptedToken { get; set; }

    /// <summary>Information about what validation has been performed on the returned payment credentials.</summary>
    [JsonProperty("assurance_details")]
    public AssuranceDetails? AssuranceDetails { get; set; }

    /// <summary>Customizes the payer experience during the approval process for the payment.</summary>
    [JsonProperty("experience_context")]
    public GooglePayExperienceContext? ExperienceContext { get; set; }
}
