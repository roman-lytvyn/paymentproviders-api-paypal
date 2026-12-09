using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Crypto payment used to fund the transaction.</summary>
public class CryptoRequest
{
    /// <summary>The two-character ISO 3166-1 purchase country code.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The name of the account holder associated with Crypto wallet.</summary>
    [JsonProperty("name")]
    public CryptoAccountHolderName? Name { get; set; }

    /// <summary>Customizes the payer experience during the approval process for the payment.</summary>
    [JsonProperty("experience_context")]
    public ExperienceContextBaseWithoutBrandShipping? ExperienceContext { get; set; }
}
