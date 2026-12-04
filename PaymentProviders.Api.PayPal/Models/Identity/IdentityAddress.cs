using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The preferred address of the user.</summary>
public class IdentityAddress
{
    /// <summary>The full street address. Can include the house number and street name.</summary>
    [JsonProperty("street_address")]
    public string? StreetAddress { get; set; }

    /// <summary>The city or locality.</summary>
    [JsonProperty("locality")]
    public string? Locality { get; set; }

    /// <summary>The state, province, prefecture, or region.</summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>The zip code or postal code.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The country.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }
}
