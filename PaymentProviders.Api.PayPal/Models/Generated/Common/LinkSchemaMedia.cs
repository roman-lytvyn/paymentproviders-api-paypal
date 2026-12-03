using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The media type and context-encoding scheme.</summary>
public class LinkSchemaMedia
{
    /// <summary>The media type. See Multipurpose Internet Mail Extensions (MIME) Part Two: Media Types.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The content-encoding scheme. See Multipurpose Internet Mail Extensions (MIME) Part One: Format of Internet Message Bodies.</summary>
    [JsonProperty("binaryEncoding")]
    public string? BinaryEncoding { get; set; }
}
