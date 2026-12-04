using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Buyer's mobile web browser context to app switch to the PayPal consumer app.</summary>
public class MobileWebContext
{
    /// <summary>Merchant preference on how the buyer can navigate back to merchant website post approving the transaction on the PayPal App.</summary>
    /// <seealso cref="MobileWebContextReturnFlow"/>
    [JsonProperty("return_flow")]
    public string? ReturnFlow { get; set; }

    /// <summary>User agent from the request originating from the buyer's device. This will be used to identify the buyer's operating system and browser versions. NOTE: Merchants must not alter or modify the buyer's device user agent.</summary>
    [JsonProperty("buyer_user_agent")]
    public string? BuyerUserAgent { get; set; }
}
