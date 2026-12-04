using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The request data or link target.</summary>
public class LinkSchema
{
    /// <summary>Any additional items.</summary>
    [JsonProperty("additionalItems")]
    public Dictionary<string, object>? AdditionalItems { get; set; }

    /// <summary>The dependencies.</summary>
    [JsonProperty("dependencies")]
    public Dictionary<string, object>? Dependencies { get; set; }

    /// <summary>An item.</summary>
    [JsonProperty("items")]
    public Dictionary<string, object>? Items { get; set; }

    /// <summary>Definitions.</summary>
    [JsonProperty("definitions")]
    public Dictionary<string, object>? Definitions { get; set; }

    /// <summary>The pattern properties.</summary>
    [JsonProperty("patternProperties")]
    public Dictionary<string, object>? PatternProperties { get; set; }

    /// <summary>The properties.</summary>
    [JsonProperty("properties")]
    public Dictionary<string, object>? Properties { get; set; }

    /// <summary>An array of sub-schemas. The data must validate against all sub-schemas.</summary>
    [JsonProperty("allOf")]
    public List<Dictionary<string, object>>? AllOf { get; set; }

    /// <summary>An array of sub-schemas. The data must validate against one or more sub-schemas.</summary>
    [JsonProperty("anyOf")]
    public List<Dictionary<string, object>>? AnyOf { get; set; }

    /// <summary>An array of sub-schemas. The data must validate against one sub-schema.</summary>
    [JsonProperty("oneOf")]
    public List<Dictionary<string, object>>? OneOf { get; set; }

    /// <summary>Not.</summary>
    [JsonProperty("not")]
    public Dictionary<string, object>? Not { get; set; }

    /// <summary>An array of links.</summary>
    [JsonProperty("links")]
    public List<Dictionary<string, object>>? Links { get; set; }

    /// <summary>The fragment resolution.</summary>
    [JsonProperty("fragmentResolution")]
    public string? FragmentResolution { get; set; }

    /// <summary>The media type and context-encoding scheme.</summary>
    [JsonProperty("media")]
    public LinkSchemaMedia? Media { get; set; }

    /// <summary>To apply this schema to the instances' URIs, start the URIs with this value.</summary>
    [JsonProperty("pathStart")]
    public string? PathStart { get; set; }
}
