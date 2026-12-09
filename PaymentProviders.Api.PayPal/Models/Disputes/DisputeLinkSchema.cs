using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The request data or link target.</summary>
public class DisputeLinkSchema
{
    /// <summary>Any additional items.</summary>
    [JsonProperty("additionalItems")]
    public Dictionary<string, dynamic>? AdditionalItems { get; set; }

    /// <summary>Any Dependencies.</summary>
    [JsonProperty("dependencies")]
    public Dictionary<string, dynamic>? Dependencies { get; set; }

    /// <summary>An item.</summary>
    [JsonProperty("items")]
    public Dictionary<string, dynamic>? Items { get; set; }

    /// <summary>The pattern properties.</summary>
    [JsonProperty("patternProperties")]
    public Dictionary<string, dynamic>? PatternProperties { get; set; }

    /// <summary>Properties.</summary>
    [JsonProperty("properties")]
    public Dictionary<string, dynamic>? Properties { get; set; }

    /// <summary>An array of sub-schemas. The data must validate against all sub-schemas.</summary>
    [JsonProperty("allOf")]
    public List<Dictionary<string, dynamic>>? AllOf { get; set; }

    /// <summary>An array of sub-schemas. The data must validate against one or more sub-schemas.</summary>
    [JsonProperty("anyOf")]
    public List<Dictionary<string, dynamic>>? AnyOf { get; set; }

    /// <summary>An array of sub-schemas. The data must validate against one sub-schema.</summary>
    [JsonProperty("oneOf")]
    public List<Dictionary<string, dynamic>>? OneOf { get; set; }

    /// <summary>Not.</summary>
    [JsonProperty("not")]
    public Dictionary<string, dynamic>? Not { get; set; }

    /// <summary>An array of links.</summary>
    [JsonProperty("links")]
    public List<Dictionary<string, dynamic>>? Links { get; set; }

    /// <summary>The fragment resolution.</summary>
    [JsonProperty("fragmentResolution")]
    public string? FragmentResolution { get; set; }

    /// <summary>The media type and context-encoding scheme.</summary>
    [JsonProperty("media")]
    public Media? Media { get; set; }

    /// <summary>To apply this schema to the instances' URIs, start the URIs with this value.</summary>
    [JsonProperty("pathStart")]
    public string? PathStart { get; set; }
}
