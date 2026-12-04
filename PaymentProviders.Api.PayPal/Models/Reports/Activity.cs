using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The currency level activity details.</summary>
public class Activity
{
    /// <summary>The gross payment amount at currency level.</summary>
    [JsonProperty("net_activity_sum")]
    public string? NetActivitySum { get; set; }

    /// <summary>The gross fee amount at currency level.</summary>
    [JsonProperty("fee_sum")]
    public string? FeeSum { get; set; }

    /// <summary>An array containing array of strings depicting accounting details (activity, count, and amount) for each record types.</summary>
    [JsonProperty("activity_details")]
    public List<List<string>>? ActivityDetails { get; set; }
}
