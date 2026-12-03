using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A structured representation of a phone number conforming to the international E.164 numbering plan format,requiring the national_number field and optionally supporting the country_code.</summary>
public class PhoneWithNationalRequiredAndCountryCode
{
    /// <summary>The country calling code (CC), in its canonical international E.164 numbering plan format. The combined length of the CC and the national number must not be greater than 15 digits. The national number consists of a national destination code (NDC) and subscriber number (SN).</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The national number, in its canonical international E.164 numbering plan format. The combined length of the country calling code (CC) and the national number must not be greater than 15 digits. The national number consists of a national destination code (NDC) and subscriber number (SN).</summary>
    [JsonProperty("national_number")]
    public string? NationalNumber { get; set; }
}
