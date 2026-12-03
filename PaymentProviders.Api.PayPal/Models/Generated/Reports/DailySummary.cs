using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The date wise accounting summary details.</summary>
public class DailySummary
{
    /// <summary>An array of currency.</summary>
    [JsonProperty("currencies")]
    public List<string>? Currencies { get; set; }

    /// <summary>An array of currency wise daily summary.</summary>
    [JsonProperty("summaries")]
    public List<Summary>? Summaries { get; set; }
}
