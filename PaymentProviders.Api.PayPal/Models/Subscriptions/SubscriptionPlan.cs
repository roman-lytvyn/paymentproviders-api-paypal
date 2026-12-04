using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The plan details.</summary>
public class SubscriptionPlan
{
    /// <summary>The unique PayPal-generated ID for the plan.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID for the product.</summary>
    [JsonProperty("product_id")]
    public string? ProductId { get; set; }

    /// <summary>The plan name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The plan status.</summary>
    /// <seealso cref="SubscriptionPlanStatus"/>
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

    /// <summary>The date and time when the plan was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the plan was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
