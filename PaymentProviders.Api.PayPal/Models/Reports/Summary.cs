using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The currency wise daily summary data.</summary>
public class Summary
{
    /// <summary>An array of record types for each currency.</summary>
    [JsonProperty("activity")]
    public List<string>? Activity { get; set; }

    /// <summary>An array containing array of strings depicting daily summaries data for a currency.</summary>
    [JsonProperty("data")]
    public List<List<string>>? Data { get; set; }
}
