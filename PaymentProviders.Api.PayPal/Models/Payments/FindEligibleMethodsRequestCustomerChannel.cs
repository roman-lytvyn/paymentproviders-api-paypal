using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Channel through which the request is being posted.</summary>
public class FindEligibleMethodsRequestCustomerChannel
{
    /// <summary>The browser used by the customer. Example: Safari, Chrome, etc.</summary>
    [JsonProperty("browser_type")]
    public string? BrowserType { get; set; }

    /// <summary>The operating system on the device used by the customer. Example: iOS 16.5, Android 30, etc.</summary>
    [JsonProperty("client_os")]
    public string? ClientOs { get; set; }

    /// <summary>The type of device used by the customer. Example: Mobile, Desktop, Tablet, etc.</summary>
    [JsonProperty("device_type")]
    public string? DeviceType { get; set; }
}
