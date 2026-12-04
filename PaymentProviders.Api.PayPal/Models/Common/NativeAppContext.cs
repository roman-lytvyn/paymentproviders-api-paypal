using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Merchant provided, buyer's native app preferences to app switch to the PayPal consumer app.</summary>
public class NativeAppContext
{
    /// <summary>The universal URL of the merchant's native app to which PayPal redirects the buyer after the buyer approves the payment.</summary>
    [JsonProperty("return_app_url")]
    public string? ReturnAppUrl { get; set; }

    /// <summary>The universal URL of the merchant's native app to which PayPal redirects the buyer after the buyer cancels the payment.</summary>
    [JsonProperty("cancel_app_url")]
    public string? CancelAppUrl { get; set; }

    /// <summary>Operating System type of the device that the buyer is using.</summary>
    /// <seealso cref="NativeAppContextOsType"/>
    [JsonProperty("os_type")]
    public string? OsType { get; set; }

    /// <summary>Operating System version of the device that the buyer is using.</summary>
    [JsonProperty("os_version")]
    public string? OsVersion { get; set; }
}
