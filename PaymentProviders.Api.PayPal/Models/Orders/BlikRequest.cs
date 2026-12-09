using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information needed to pay using BLIK.</summary>
public class BlikRequest
{
    /// <summary>The name of the account holder associated with this payment method.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The two-character ISO 3166-1 country code.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The email address of the account holder associated with this payment method.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>Customizes the payer experience during the approval process for the payment.</summary>
    [JsonProperty("experience_context")]
    public BlikExperienceContext? ExperienceContext { get; set; }

    /// <summary>The level_0 integration flow object.</summary>
    [JsonProperty("level_0")]
    public BlikSeamless? Level0 { get; set; }

    /// <summary>The one-click integration flow object.</summary>
    [JsonProperty("one_click")]
    public BlikOneClick? OneClick { get; set; }
}
