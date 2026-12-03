using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The balance summary for all currencies.</summary>
public class BalanceSummary
{
    /// <summary>An array of balance summary column names.</summary>
    [JsonProperty("columns")]
    public List<string>? Columns { get; set; }

    /// <summary>An array containing array of strings depicting balance summaries data for each currency.</summary>
    [JsonProperty("data")]
    public List<List<string>>? Data { get; set; }
}
