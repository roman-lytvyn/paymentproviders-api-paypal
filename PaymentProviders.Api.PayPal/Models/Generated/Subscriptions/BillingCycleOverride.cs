using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The billing cycle details to override at subscription level. The subscription billing cycle definition has to adhere to the plan billing cycle definition.</summary>
public class BillingCycleOverride
{
    /// <summary>The active pricing scheme for this billing cycle. A free trial billing cycle does not require a pricing scheme.</summary>
    [JsonProperty("pricing_scheme")]
    public SubscriptionPricingScheme? PricingScheme { get; set; }

    /// <summary>The order in which this cycle is to run among other billing cycles. For example, a trial billing cycle has a <c>sequence</c> of <c>1</c> while a regular billing cycle has a <c>sequence</c> of <c>2</c>, so that trial cycle runs before the regular cycle.</summary>
    [JsonProperty("sequence")]
    public long? Sequence { get; set; }

    /// <summary>The number of times this billing cycle gets executed. Trial billing cycles can only be executed a finite number of times (value between <c>1</c> and <c>999</c> for <c>total_cycles</c>). Regular billing cycles can be executed infinite times (value of <c>0</c> for <c>total_cycles</c>) or a finite number of times (value between <c>1</c> and <c>999</c> for <c>total_cycles</c>).</summary>
    [JsonProperty("total_cycles")]
    public long? TotalCycles { get; set; }
}
