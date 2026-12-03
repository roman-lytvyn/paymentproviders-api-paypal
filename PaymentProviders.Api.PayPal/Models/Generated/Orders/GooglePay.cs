using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Google Pay Wallet payment data.</summary>
public class GooglePay
{
    /// <summary>Name on the account holder associated with Google Pay.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The email address of the account holder associated with Google Pay.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number of account holder, in its canonical international E.164 numbering plan format. Supports only the <c>national_number</c> property.</summary>
    [JsonProperty("phone_number")]
    public PhoneWithNationalRequiredAndCountryCode? PhoneNumber { get; set; }

    /// <summary>The Card from Google Pay Wallet used to fund the payment.</summary>
    [JsonProperty("card")]
    public GooglePayCardResponse? Card { get; set; }
}
