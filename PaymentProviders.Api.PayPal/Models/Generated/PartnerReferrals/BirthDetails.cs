using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Date of birth data provided by the user</summary>
public class BirthDetails
{
    /// <summary>date of birth, fomrat Internet date and time format.</summary>
    [JsonProperty("date_of_birth")]
    public string? DateOfBirth { get; set; }
}
