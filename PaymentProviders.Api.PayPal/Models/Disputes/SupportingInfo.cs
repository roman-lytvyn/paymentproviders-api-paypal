using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A merchant- or customer-submitted supporting information.</summary>
public class SupportingInfo
{
    /// <summary>Any supporting notes.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>An array of metadata for the documents which were uploaded as supporting information for the dispute.</summary>
    [JsonProperty("documents")]
    public List<Document>? Documents { get; set; }

    /// <summary>The source of the Information.</summary>
    /// <seealso cref="SupportingInfoSource"/>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>The date and time when the information was received, in Internet date and time format.</summary>
    [JsonProperty("provided_time")]
    public string? ProvidedTime { get; set; }

    /// <summary>The dispute life cycle stage for the supporting info.</summary>
    /// <seealso cref="DisputeLifecycleStage"/>
    [JsonProperty("dispute_life_cycle_stage")]
    public string? DisputeLifeCycleStage { get; set; }
}
