using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Metadata for merchant-managed recurring billing plans. Valid only during the saved payment method token or billing agreement creation.</summary>
public class OrderBillingPlan
{
    /// <summary>An array of billing cycles for trial billing and regular billing. A plan can have at most two trial cycles and only one regular cycle.</summary>
    [JsonProperty("billing_cycles")]
    public List<BillingCycle>? BillingCycles { get; set; }

    /// <summary>The setup fee for the recurring plan. Ensure its part of the item amount.</summary>
    [JsonProperty("setup_fee")]
    public Money? SetupFee { get; set; }

    /// <summary>Name of the recurring plan.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
