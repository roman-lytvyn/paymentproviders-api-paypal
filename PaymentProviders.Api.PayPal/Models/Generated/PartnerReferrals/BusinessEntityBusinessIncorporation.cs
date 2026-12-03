using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Business incorporation information.</summary>
public class BusinessEntityBusinessIncorporation
{
    /// <summary>The incorporation country code.</summary>
    [JsonProperty("incorporation_country_code")]
    public string? IncorporationCountryCode { get; set; }

    /// <summary>date of incorporation</summary>
    [JsonProperty("incorporation_date")]
    public string? IncorporationDate { get; set; }
}
