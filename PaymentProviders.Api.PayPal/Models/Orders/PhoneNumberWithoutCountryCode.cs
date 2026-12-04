using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A structured representation of a phone number conforming to the international E.164 numbering plan format,requiring only the national_number field.</summary>
public class PhoneNumberWithoutCountryCode
{
    /// <summary>The national number, in its canonical international E.164 numbering plan format. The combined length of the country calling code (CC) and the national number must not be greater than 15 digits. The national number consists of a national destination code (NDC) and subscriber number (SN).</summary>
    [JsonProperty("national_number")]
    public string? NationalNumber { get; set; }
}
