using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The regular and trial execution details for a billing cycle.</summary>
public class CycleExecution
{
    /// <summary>The type of the billing cycle.</summary>
    /// <seealso cref="CycleExecutionTenureType"/>
    [JsonProperty("tenure_type")]
    public string? TenureType { get; set; }

    /// <summary>The order in which to run this cycle among other billing cycles.</summary>
    [JsonProperty("sequence")]
    public long? Sequence { get; set; }

    /// <summary>The number of billing cycles that have completed.</summary>
    [JsonProperty("cycles_completed")]
    public long? CyclesCompleted { get; set; }

    /// <summary>For a finite billing cycle, cycles_remaining is the number of remaining cycles. For an infinite billing cycle, cycles_remaining is set as 0.</summary>
    [JsonProperty("cycles_remaining")]
    public long? CyclesRemaining { get; set; }

    /// <summary>The active pricing scheme version for the billing cycle.</summary>
    [JsonProperty("current_pricing_scheme_version")]
    public long? CurrentPricingSchemeVersion { get; set; }

    /// <summary>The number of times this billing cycle gets executed. Trial billing cycles can only be executed a finite number of times (value between <c>1</c> and <c>999</c> for <c>total_cycles</c>). Regular billing cycles can be executed infinite times (value of <c>0</c> for <c>total_cycles</c>) or a finite number of times (value between <c>1</c> and <c>999</c> for <c>total_cycles</c>).</summary>
    [JsonProperty("total_cycles")]
    public long? TotalCycles { get; set; }
}
