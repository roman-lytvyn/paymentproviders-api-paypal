using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information about the decrypted apple pay payment data for the token like cryptogram, eci indicator.</summary>
public class ApplePayPaymentData
{
    /// <summary>Online payment cryptogram, as defined by 3D Secure. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>ECI indicator, as defined by 3- Secure. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("eci_indicator")]
    public string? EciIndicator { get; set; }

    /// <summary>Encoded Apple Pay EMV Payment Structure used for payments in China. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("emv_data")]
    public string? EmvData { get; set; }

    /// <summary>Bank Key encrypted Apple Pay PIN. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("pin")]
    public string? Pin { get; set; }
}
