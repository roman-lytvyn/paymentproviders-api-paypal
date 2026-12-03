using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An inline plan object to customise the subscription. You can override plan level default attributes by providing customised values for the subscription in this object.</summary>
public class PlanOverride
{
    /// <summary>An array of billing cycles for trial billing and regular billing. The subscription billing cycle definition has to adhere to the plan billing cycle definition.</summary>
    [JsonProperty("billing_cycles")]
    public List<BillingCycleOverride>? BillingCycles { get; set; }

    /// <summary>The payment preferences to override at subscription level.</summary>
    [JsonProperty("payment_preferences")]
    public PaymentPreferencesOverride? PaymentPreferences { get; set; }

    /// <summary>The tax details.</summary>
    [JsonProperty("taxes")]
    public TaxesOverride? Taxes { get; set; }
}
