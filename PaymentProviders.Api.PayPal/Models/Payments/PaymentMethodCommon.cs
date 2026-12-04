using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Common response fields for all payment methods.</summary>
public class PaymentMethodCommon
{
    /// <summary>Indicates if the payment method can be vaulted or not. A true value indicates the payment method can be vaulted using our vaults product. If false, vaulting is not currently supported for this payment method.</summary>
    [JsonProperty("can_be_vaulted")]
    public bool? CanBeVaulted { get; set; }

    /// <summary>Returns a country_code which is derived from the buyer's country.</summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Returns a product code.</summary>
    /// <seealso cref="CreditProductButtonCode"/>
    [JsonProperty("product_code")]
    public string? ProductCode { get; set; }
}
