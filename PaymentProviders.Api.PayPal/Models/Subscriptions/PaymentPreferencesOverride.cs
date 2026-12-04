using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment preferences to override at subscription level.</summary>
public class PaymentPreferencesOverride
{
    /// <summary>Indicates whether to automatically bill the outstanding amount in the next billing cycle.</summary>
    [JsonProperty("auto_bill_outstanding")]
    public bool? AutoBillOutstanding { get; set; }

    /// <summary>The initial set-up fee for the service.</summary>
    [JsonProperty("setup_fee")]
    public Money? SetupFee { get; set; }

    /// <summary>The action to take on the subscription if the initial payment for the setup fails.</summary>
    /// <seealso cref="PaymentPreferencesOverrideSetupFeeFailureAction"/>
    [JsonProperty("setup_fee_failure_action")]
    public string? SetupFeeFailureAction { get; set; }

    /// <summary>The maximum number of payment failures before a subscription is suspended. For example, if <c>payment_failure_threshold</c> is <c>2</c>, the subscription automatically updates to the <c>SUSPEND</c> state if two consecutive payments fail.</summary>
    [JsonProperty("payment_failure_threshold")]
    public long? PaymentFailureThreshold { get; set; }
}
