using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Response for PayPal.</summary>
public class Paypal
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

    /// <summary>Flag that indicates if the customer is in the PayPal network. This value will be included in the response if the include_account_details flag is set to "true" in the API request.</summary>
    [JsonProperty("eligible_in_paypal_network")]
    public bool? EligibleInPaypalNetwork { get; set; }

    /// <summary>Indicates if the payment method is recommended or not. A true value indicates the customer is payment ready and this payment method may be presented upfront.</summary>
    [JsonProperty("recommended")]
    public bool? Recommended { get; set; }

    /// <summary>This value is included in the response when recommended is true for a payment method. It indicates the priority of recommendation for payment readiness of eligible payment methods with lowest number taking the highest precedence.</summary>
    [JsonProperty("recommended_priority")]
    public long? RecommendedPriority { get; set; }
}
