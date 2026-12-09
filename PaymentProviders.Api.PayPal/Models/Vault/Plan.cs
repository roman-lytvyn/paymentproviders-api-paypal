using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The merchant level Recurring Billing plan metadata for the Billing Agreement.</summary>
public class Plan
{
    /// <summary>An array of billing cycles for trial billing and regular billing. A plan can have at most two trial cycles and only one regular cycle.</summary>
    [JsonProperty("billing_cycles")]
    public List<BillingCycle>? BillingCycles { get; set; }

    /// <summary>Product details associated with any one-time product purchase.</summary>
    [JsonProperty("product")]
    public dynamic? Product { get; set; }

    /// <summary>Price and currency for any one-time charges due at plan signup.</summary>
    [JsonProperty("one_time_charges")]
    public OneTimeCharges? OneTimeCharges { get; set; }

    /// <summary>Name of the recurring plan.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
