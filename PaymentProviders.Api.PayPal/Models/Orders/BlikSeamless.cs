using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information used to pay using BLIK level_0 flow.</summary>
public class BlikSeamless
{
    /// <summary>The 6-digit code used to authenticate a consumer within BLIK.</summary>
    [JsonProperty("auth_code")]
    public string? AuthCode { get; set; }
}
