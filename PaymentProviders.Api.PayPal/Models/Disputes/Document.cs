using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An uploaded document as a binary object that supports a dispute.</summary>
public class Document
{
    /// <summary>The document name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The downloadable URL for the document for which the client has access. Note: Document download may require some configuration setup and available as a limited release at this time. For more information, reach out to your PayPal account manager. .</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }
}
