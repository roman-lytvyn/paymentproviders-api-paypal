using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The response to a request to update the quantity of the product or service in a subscription. You can also use this method to switch the plan and update the <c>shipping_amount</c> and <c>shipping_address</c> values for the subscription. This type of update requires the buyer's consent.</summary>
public class SubscriptionReviseResponse
{
    /// <summary>The unique PayPal-generated ID for the plan.</summary>
    [JsonProperty("plan_id")]
    public string? PlanId { get; set; }

    /// <summary>The quantity of the product or service in the subscription.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>The shipping charges.</summary>
    [JsonProperty("shipping_amount")]
    public Money? ShippingAmount { get; set; }

    /// <summary>The shipping address of the subscriber.</summary>
    [JsonProperty("shipping_address")]
    public SubscriptionShippingDetail? ShippingAddress { get; set; }

    /// <summary>An inline plan object to customise the subscription. You can override plan level default attributes by providing customised values for the subscription in this object. Any existing overrides will not be carried forward during subscription revise.</summary>
    [JsonProperty("plan")]
    public PlanOverride? Plan { get; set; }

    /// <summary>Indicates whether the subscription has overridden any plan attributes.</summary>
    [JsonProperty("plan_overridden")]
    public bool? PlanOverridden { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
