using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The frequency of the billing cycle.</summary>
public class Frequency
{
    /// <summary>The interval at which the subscription is charged or billed.</summary>
    /// <seealso cref="FrequencyIntervalUnit"/>
    [JsonProperty("interval_unit")]
    public string? IntervalUnit { get; set; }

    /// <summary>The number of intervals after which a subscriber is billed. For example, if the <c>interval_unit</c> is <c>DAY</c> with an <c>interval_count</c> of <c>2</c>, the subscription is billed once every two days. The following table lists the maximum allowed values for the <c>interval_count</c> for each <c>interval_unit</c>: <c>Interval unit</c> Maximum interval count <c>DAY</c> 365 <c>WEEK</c> 52 <c>MONTH</c> 12 <c>YEAR</c> 1</summary>
    [JsonProperty("interval_count")]
    public long? IntervalCount { get; set; }
}
