using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The phone details. Includes the phone number and type.</summary>
public class PhoneDetail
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

    /// <summary>The phone type.</summary>
    /// <seealso cref="PhoneDetailPhoneType"/>
    [JsonProperty("phone_type")]
    public string? PhoneType { get; set; }
}
