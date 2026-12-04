using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A payment web experience profile.</summary>
public class WebProfile
{
    /// <summary>The ID of the web experience profile.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The web experience profile name. Must be unique for a set of profiles for a merchant.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Indicates whether the profile persists for three hours or permanently. To persist the profile permanently, set to <c>false</c>. To persist the profile for three hours, set to <c>true</c>.</summary>
    [JsonProperty("temporary")]
    public bool? Temporary { get; set; }

    /// <summary>The flow configuration parameters.</summary>
    [JsonProperty("flow_config")]
    public FlowConfig? FlowConfig { get; set; }

    /// <summary>The input field customization parameters.</summary>
    [JsonProperty("input_fields")]
    public InputFields? InputFields { get; set; }

    /// <summary>The style and presentation parameters.</summary>
    [JsonProperty("presentation")]
    public Presentation? Presentation { get; set; }
}
