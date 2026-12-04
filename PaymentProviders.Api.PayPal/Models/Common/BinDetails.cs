using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Bank Identification Number (BIN) details used to fund a payment.</summary>
public class BinDetails
{
    /// <summary>The Bank Identification Number (BIN) signifies the number that is being used to identify the granular level details (except the PII information) of the card.</summary>
    [JsonProperty("bin")]
    public string? Bin { get; set; }

    /// <summary>The issuer of the card instrument.</summary>
    [JsonProperty("issuing_bank")]
    public string? IssuingBank { get; set; }

    /// <summary>The two-character ISO-3166-1 country code of the bank.</summary>
    [JsonProperty("bin_country_code")]
    public string? BinCountryCode { get; set; }

    /// <summary>The type of card product assigned to the BIN by the issuer. These values are defined by the issuer and may change over time. Some examples include: PREPAID_GIFT, CONSUMER, CORPORATE.</summary>
    [JsonProperty("products")]
    public List<string>? Products { get; set; }
}
