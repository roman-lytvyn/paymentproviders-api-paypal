using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The create plan request details.</summary>
public class PlanCreateRequest
{
    /// <summary>The ID of the product created through Catalog Products API.</summary>
    [JsonProperty("product_id")]
    public string? ProductId { get; set; }

    /// <summary>The plan name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The initial state of the plan. Allowed input values are CREATED and ACTIVE.</summary>
    /// <seealso cref="PlanCreateRequestStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The detailed description of the plan.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>An array of billing cycles for trial billing and regular billing. A plan can have at most two trial cycles and only one regular cycle.</summary>
    [JsonProperty("billing_cycles")]
    public List<SubscriptionBillingCycle>? BillingCycles { get; set; }

    /// <summary>The payment preferences for a subscription.</summary>
    [JsonProperty("payment_preferences")]
    public PaymentPreferences? PaymentPreferences { get; set; }

    /// <summary>The merchant preferences for a subscription.</summary>
    [JsonProperty("merchant_preferences")]
    public MerchantPreferences? MerchantPreferences { get; set; }

    /// <summary>The tax details.</summary>
    [JsonProperty("taxes")]
    public Taxes? Taxes { get; set; }

    /// <summary>Indicates whether you can subscribe to this plan by providing a quantity for the goods or service.</summary>
    [JsonProperty("quantity_supported")]
    public bool? QuantitySupported { get; set; }
}
