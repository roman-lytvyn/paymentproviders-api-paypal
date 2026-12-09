using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payer information.</summary>
public class PayerInfo
{
    /// <summary>The PayPal` customer account ID.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The primary phone number of the payer.</summary>
    [JsonProperty("phone_number")]
    public Phone? PhoneNumber { get; set; }

    /// <summary>The address status of the payer. Value is either: <c>Y</c>. Verified. <c>N</c>. Not verified.</summary>
    [JsonProperty("address_status")]
    public string? AddressStatus { get; set; }

    /// <summary>The status of the payer. Value is <c>Y</c> or <c>N</c>.</summary>
    [JsonProperty("payer_status")]
    public string? PayerStatus { get; set; }

    /// <summary>The payer name.</summary>
    [JsonProperty("payer_name")]
    public PayPalName? PayerName { get; set; }

    /// <summary>The two-character ISO 3166-1 code that identifies the country or region of the payer. Note: The country code for Great Britain is <c>GB</c> and not <c>UK</c> as used in the top-level domain names for that country. Use the <c>C2</c> country code for China worldwide for comparable uncontrolled price (CUP) method, bank card, and cross-border transactions.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>The payer address.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }
}
