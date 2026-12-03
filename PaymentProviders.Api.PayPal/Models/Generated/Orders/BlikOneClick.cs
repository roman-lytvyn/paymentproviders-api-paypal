using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information used to pay using BLIK one-click flow.</summary>
public class BlikOneClick
{
    /// <summary>The 6-digit code used to authenticate a consumer within BLIK.</summary>
    [JsonProperty("auth_code")]
    public string? AuthCode { get; set; }

    /// <summary>The merchant generated, unique reference serving as a primary identifier for accounts connected between Blik and a merchant.</summary>
    [JsonProperty("consumer_reference")]
    public string? ConsumerReference { get; set; }

    /// <summary>A bank defined identifier used as a display name to allow the payer to differentiate between multiple registered bank accounts.</summary>
    [JsonProperty("alias_label")]
    public string? AliasLabel { get; set; }

    /// <summary>A Blik-defined identifier for a specific Blik-enabled bank account that is associated with a given merchant. Used only in conjunction with a Consumer Reference.</summary>
    [JsonProperty("alias_key")]
    public string? AliasKey { get; set; }
}
