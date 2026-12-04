using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Code snippet to place the PayPal button on your site. Applicable only when integration_mode="BUTTON" &amp; type="BUY_NOW".</summary>
public class Single
{
    /// <summary>Paste this code in your page's body tag, ideally near your product. You can repeat this for each payment resource you have on the page.</summary>
    [JsonProperty("body")]
    public string? Body { get; set; }
}
