using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>CallBack Configuration that the merchant can provide to PayPal/Venmo.</summary>
public class CallbackConfiguration
{
    /// <summary>An array of callback events merchant can subscribe to for the corresponding callback url.</summary>
    /// <seealso cref="CallbackConfigurationCallbackEvents"/>
    [JsonProperty("callback_events")]
    public List<string>? CallbackEvents { get; set; }

    /// <summary>Merchant provided CallBack url.PayPal/Venmo will use this url to call the merchant back when the events occur .PayPal/Venmo expects a secured url usually in the https format.merchant can append the cart id or other params part of the url as query or path params.</summary>
    [JsonProperty("callback_url")]
    public string? CallbackUrl { get; set; }
}
