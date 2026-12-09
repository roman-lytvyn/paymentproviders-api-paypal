using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class Subscription
{
    /// <summary>The status of the subscription.</summary>
    /// <seealso cref="SubscriptionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The reason or notes for the status of the subscription.</summary>
    [JsonProperty("status_change_note")]
    public string? StatusChangeNote { get; set; }

    /// <summary>The date and time, in Internet date and time format. Seconds are required while fractional seconds are optional. Note: The regular expression provides guidance but does not reject all invalid dates.</summary>
    [JsonProperty("status_update_time")]
    public string? StatusUpdateTime { get; set; }

    /// <summary>The PayPal-generated ID for the subscription.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the plan.</summary>
    [JsonProperty("plan_id")]
    public string? PlanId { get; set; }

    /// <summary>The date and time, in Internet date and time format. Seconds are required while fractional seconds are optional. Note: The regular expression provides guidance but does not reject all invalid dates.</summary>
    [JsonProperty("start_time")]
    public string? StartTime { get; set; }

    /// <summary>The quantity of the product in the subscription.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>The currency and amount for a financial transaction, such as a balance or payment due.</summary>
    [JsonProperty("shipping_amount")]
    public Money? ShippingAmount { get; set; }

    [JsonProperty("subscriber")]
    public Subscriber? Subscriber { get; set; }

    /// <summary>The billing details for the subscription. If the subscription was or is active, these fields are populated.</summary>
    [JsonProperty("billing_info")]
    public SubscriptionBillingInfo? BillingInfo { get; set; }

    /// <summary>The date and time, in Internet date and time format. Seconds are required while fractional seconds are optional. Note: The regular expression provides guidance but does not reject all invalid dates.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time, in Internet date and time format. Seconds are required while fractional seconds are optional. Note: The regular expression provides guidance but does not reject all invalid dates.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>The payer's holding preference for subscriptions payments.</summary>
    [JsonProperty("payer_holding_preference")]
    public dynamic? PayerHoldingPreference { get; set; }

    /// <summary>The custom id for the subscription. Can be invoice id.</summary>
    [JsonProperty("custom_id")]
    public string? CustomId { get; set; }

    /// <summary>Indicates whether the subscription has overridden any plan attributes.</summary>
    [JsonProperty("plan_overridden")]
    public bool? PlanOverridden { get; set; }

    /// <summary>The plan details.</summary>
    [JsonProperty("plan")]
    public SubscriptionSubscriptionPlan? Plan { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
