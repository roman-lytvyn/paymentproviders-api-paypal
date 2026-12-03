using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An email address at which the person or business can be contacted.</summary>
public class Email
{
    /// <summary>The role of the email address.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The internationalized email address. Note: Up to 64 characters are allowed before and 255 characters are allowed after the <c>@</c> sign. However, the generally accepted maximum length for an email address is 254 characters. The pattern verifies that an unquoted <c>@</c> sign exists.</summary>
    [JsonProperty("email")]
    public string? EmailValue { get; set; }
}
