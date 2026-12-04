using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The phone information.</summary>
public class VaultPhoneWithType
{
    /// <summary>The phone type.</summary>
    /// <seealso cref="PhoneType"/>
    [JsonProperty("phone_type")]
    public string? PhoneType { get; set; }

    /// <summary>The phone number, in its canonical international E.164 numbering plan format.</summary>
    [JsonProperty("phone_number")]
    public PhoneWithTypePhoneNumber? PhoneNumber { get; set; }
}
