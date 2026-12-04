using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The billing cycle providing details of the billing frequency, amount, duration and if the billing cycle is a free, discounted or regular billing cycle. The sequence of the billing cycle will be in the following order - free trial billing cycle(s), discounted trial billing cycle(s), regular billing cycle(s).</summary>
public class BillingCycle
{
    /// <summary>The tenure type of the billing cycle identifies if the billing cycle is a trial(free or discounted) or regular billing cycle.</summary>
    /// <seealso cref="BillingCycleTenureType"/>
    [JsonProperty("tenure_type")]
    public string? TenureType { get; set; }

    /// <summary>The active pricing scheme for this billing cycle. A free trial billing cycle does not require a pricing scheme.</summary>
    [JsonProperty("pricing_scheme")]
    public PricingScheme? PricingScheme { get; set; }

    /// <summary>The number of times this billing cycle gets executed. Trial billing cycles can only be executed a finite number of times (value between <c>1</c> and <c>999</c> for <c>total_cycles</c>). Regular billing cycles can be executed infinite times (value of <c>0</c> for <c>total_cycles</c>) or a finite number of times (value between <c>1</c> and <c>999</c> for <c>total_cycles</c>).</summary>
    [JsonProperty("total_cycles")]
    public long? TotalCycles { get; set; }

    /// <summary>The order in which this cycle is to run among other billing cycles. For example, a trial billing cycle has a <c>sequence</c> of <c>1</c> while a regular billing cycle has a <c>sequence</c> of <c>2</c>, so that trial cycle runs before the regular cycle.</summary>
    [JsonProperty("sequence")]
    public long? Sequence { get; set; }

    /// <summary>The start date for the billing cycle, in YYYY-MM-DD. This field should be not be provided if the billing cycle starts at the time of checkout. When this field is not provided, the billing cycle amount will be included in any data validations confirming that the total provided by the merchant match the sum of individual items due at the time of checkout. Only one billing cycle (with sequence equal to 1) can have a no start date.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>The frequency details for this billing cycle.</summary>
    [JsonProperty("frequency")]
    public object? Frequency { get; set; }
}
