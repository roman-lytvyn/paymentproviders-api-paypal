using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Variant dimension structure with multiple options. Each variant can have multiple options, and only one variant can be marked as primary.</summary>
public class Dimension
{
    /// <summary>The name of the variant dimension (e.g., "Size", "Color").</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Only one dimension has <c>primary</c> set to true. Only options in the primary dimension can have <c>unit_amount</c>.</summary>
    [JsonProperty("primary")]
    public bool? Primary { get; set; }

    /// <summary>List of option available.</summary>
    [JsonProperty("options")]
    public List<DimensionOption>? Options { get; set; }
}
