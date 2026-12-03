using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The billing details for the subscription. If the subscription was or is active, these fields are populated.</summary>
public class SubscriptionBillingInfo
{
    /// <summary>The total pending bill amount, to be paid by the subscriber.</summary>
    [JsonProperty("outstanding_balance")]
    public Money? OutstandingBalance { get; set; }

    /// <summary>The trial and regular billing executions.</summary>
    [JsonProperty("cycle_executions")]
    public List<CycleExecution>? CycleExecutions { get; set; }

    /// <summary>The details for the last payment of the subscription.</summary>
    [JsonProperty("last_payment")]
    public LastPaymentDetails? LastPayment { get; set; }

    /// <summary>The next date and time for billing this subscription, in Internet date and time format.</summary>
    [JsonProperty("next_billing_time")]
    public string? NextBillingTime { get; set; }

    /// <summary>The date and time when the final billing cycle occurs, in Internet date and time format.</summary>
    [JsonProperty("final_payment_time")]
    public string? FinalPaymentTime { get; set; }

    /// <summary>The number of consecutive payment failures. Resets to <c>0</c> after a successful payment. If this reaches the <c>payment_failure_threshold</c> value, the subscription updates to the <c>SUSPENDED</c> state.</summary>
    [JsonProperty("failed_payments_count")]
    public long? FailedPaymentsCount { get; set; }

    /// <summary>The details for the last failed payment of the subscription.</summary>
    [JsonProperty("last_failed_payment")]
    public FailedPaymentDetails? LastFailedPayment { get; set; }
}
