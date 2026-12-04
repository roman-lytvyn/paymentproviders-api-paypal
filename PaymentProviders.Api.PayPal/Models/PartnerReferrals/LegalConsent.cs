using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer-provided consent.</summary>
public class LegalConsent
{
    /// <summary>The type of consent. <c>SHARE_DATA_CONSENT</c> gives consent to you to share your customer's data with PayPal.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Indicates whether the customer agreed to share this type of data. To give consent, specify <c>true</c>. To withhold consent, specify <c>false</c>.</summary>
    [JsonProperty("granted")]
    public bool? Granted { get; set; }
}
