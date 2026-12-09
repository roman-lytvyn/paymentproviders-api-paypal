using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information used to pay using P24(Przelewy24).</summary>
public class P24
{
    /// <summary>The name of the account holder associated with this payment method.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The email address of the account holder associated with this payment method.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The two-character ISO 3166-1 country code.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>P24 generated payment description.</summary>
    [JsonProperty("payment_descriptor")]
    public string? PaymentDescriptor { get; set; }

    /// <summary>Numeric identifier of the payment scheme or bank used for the payment.</summary>
    [JsonProperty("method_id")]
    public string? MethodId { get; set; }

    /// <summary>Friendly name of the payment scheme or bank used for the payment.</summary>
    [JsonProperty("method_description")]
    public string? MethodDescription { get; set; }
}
