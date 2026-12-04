using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The request-related HATEOAS link information.</summary>
public class DisputeLinkDescription
{
    /// <summary>The complete target URL. To make the related call, combine the method with this URI Template-formatted link. For pre-processing, include the <c>$</c>, <c>(</c>, and <c>)</c> characters. The <c>href</c> is the key HATEOAS component that links a completed call with a subsequent call.</summary>
    [JsonProperty("href")]
    public string? Href { get; set; }

    /// <summary>The link relation type, which serves as an ID for a link that unambiguously describes the semantics of the link. See Link Relations.</summary>
    [JsonProperty("rel")]
    public string? Rel { get; set; }

    /// <summary>The HTTP method required to make the related call.</summary>
    /// <seealso cref="DisputeLinkDescriptionMethod"/>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>The link title.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The media type, as defined by RFC 2046. Describes the link target.</summary>
    [JsonProperty("mediaType")]
    public string? MediaType { get; set; }

    /// <summary>The media type in which to submit the request data.</summary>
    [JsonProperty("encType")]
    public string? EncType { get; set; }

    /// <summary>The schema that describes the request data.</summary>
    [JsonProperty("schema")]
    public DisputeLinkSchema? Schema { get; set; }

    /// <summary>The schema that describes the link target.</summary>
    [JsonProperty("targetSchema")]
    public DisputeLinkSchema? TargetSchema { get; set; }
}
