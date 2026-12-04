using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Code snippets holds the code needed to inject payment resources for merchant experience. Only applicable when integration_mode="BUTTON" &amp; type="BUY_NOW".</summary>
public class CodeSnippet
{
    /// <summary>Code snippet to place the PayPal button on your site. Applicable only when integration_mode="BUTTON" &amp; type="BUY_NOW".</summary>
    [JsonProperty("single")]
    public Single? Single { get; set; }

    /// <summary>Code snippets to place the PayPal buttons on your site.</summary>
    [JsonProperty("stacked")]
    public List<CodeSnippetStacked>? Stacked { get; set; }
}
