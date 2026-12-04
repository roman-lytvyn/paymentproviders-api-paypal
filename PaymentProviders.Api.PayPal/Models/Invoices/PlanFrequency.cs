using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The frequency of the recurring invoice series cycle.</summary>
public class PlanFrequency
{
    /// <summary>The time unit for the recurring invoice cycle interval. Used together with interval_count to determine the frequency of invoice generation.</summary>
    /// <seealso cref="PlanFrequencyIntervalUnit"/>
    [JsonProperty("interval_unit")]
    public string? IntervalUnit { get; set; }

    /// <summary>The number of intervals between each recurring invoice cycle. For example, an interval_count of 2 with interval_unit of MONTH means the invoice recurs every 2 months.</summary>
    [JsonProperty("interval_count")]
    public long? IntervalCount { get; set; }
}
