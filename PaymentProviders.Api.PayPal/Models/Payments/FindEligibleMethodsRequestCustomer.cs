using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customer who is making a purchase from the merchant/partner.</summary>
public class FindEligibleMethodsRequestCustomer
{
    /// <summary>Country from which the customer is purchasing products/services from the merchant/partner. Result will factor in local payment methods that are available in the country mentioned. Value should be in the 2-character ISO 3166-1 code format.</summary>
    /// <seealso cref="PayPalCountries"/>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>Channel through which the request is being posted. This object intends to collect information such as browser, operating system, device of the buyer. If both channel and User-Agent header are passed, data passed in the channel object takes precedence and User-Agent header will be used for information not provided in channel object.</summary>
    [JsonProperty("channel")]
    public FindEligibleMethodsRequestCustomerChannel? Channel { get; set; }

    /// <summary>The unique ID for a customer in merchant's or partner's system of records.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The internationalized email address. Note: Up to 64 characters are allowed before and 255 characters are allowed after the <c>@</c> sign. However, the generally accepted maximum length for an email address is 254 characters. The pattern verifies that an unquoted <c>@</c> sign exists.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The phone number in its canonical international E.164 numbering plan format.</summary>
    [JsonProperty("phone")]
    public Phone? Phone { get; set; }
}
