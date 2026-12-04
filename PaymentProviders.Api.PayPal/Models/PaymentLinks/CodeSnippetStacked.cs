using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Code snippets to place the PayPal buttons on your site. It supports 2 flavours "REACT", "HTML". Applicable only when integration_mode="BUTTON" &amp; type="BUY_NOW".</summary>
public class CodeSnippetStacked
{
    /// <summary>To identify the flavour of code snippets for stacked button (e.g. "HTML", "REACT").</summary>
    /// <seealso cref="CodeSnippetStackedFramework"/>
    [JsonProperty("framework")]
    public string? Framework { get; set; }

    /// <summary>Paste this code in your website’s head (or at the top of your page’s body above the Part 2 code) only once per page.</summary>
    [JsonProperty("head")]
    public string? Head { get; set; }

    /// <summary>Paste this code in your page's body.</summary>
    [JsonProperty("body")]
    public string? Body { get; set; }

    /// <summary>Paste this code in the page where you want the button to show up, near your product.</summary>
    [JsonProperty("button_placement")]
    public string? ButtonPlacement { get; set; }
}
