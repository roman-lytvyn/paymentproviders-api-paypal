using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The net activity details for all currencies.</summary>
public class NetActivity
{
    /// <summary>An array of currency.</summary>
    [JsonProperty("currencies")]
    public List<string>? Currencies { get; set; }

    /// <summary>An array of activity details column.</summary>
    [JsonProperty("columns")]
    public List<string>? Columns { get; set; }

    /// <summary>An array of containing net-activity, fee and record-type values.</summary>
    [JsonProperty("activities")]
    public List<Activity>? Activities { get; set; }
}
