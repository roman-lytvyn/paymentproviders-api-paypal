using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Payment Token info for Venmo payment source.</summary>
public class VenmoPaymentTokenInfo
{
    /// <summary>The Venmo username, as chosen by the user.</summary>
    [JsonProperty("user_name")]
    public string? UserName { get; set; }
}
