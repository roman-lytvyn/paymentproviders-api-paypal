using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class BusinessPhoneDetail
{
    /// <summary>The country calling code (CC), in its canonical international E.164 numbering plan format. The combined length of the CC and the national number must not be greater than 15 digits. The national number consists of a national destination code (NDC) and subscriber number (SN).</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The national number, in its canonical international E.164 numbering plan format. The combined length of the country calling code (CC) and the national number must not be greater than 15 digits. The national number consists of a national destination code (NDC) and subscriber number (SN).</summary>
    [JsonProperty("national_number")]
    public string? NationalNumber { get; set; }

    /// <summary>The extension number.</summary>
    [JsonProperty("extension_number")]
    public string? ExtensionNumber { get; set; }

    /// <summary>The type of phone number provided. For example, home, work, or mobile.</summary>
    /// <seealso cref="BusinessPhoneType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
