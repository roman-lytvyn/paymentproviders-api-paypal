using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The create subscription request details.</summary>
public class SubscriptionRequestPost
{
    /// <summary>The ID of the plan.</summary>
    [JsonProperty("plan_id")]
    public string? PlanId { get; set; }

    /// <summary>The date and time when the subscription started, in Internet date and time format.</summary>
    [JsonProperty("start_time")]
    public string? StartTime { get; set; }

    /// <summary>The quantity of the product in the subscription.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>The shipping charges.</summary>
    [JsonProperty("shipping_amount")]
    public Money? ShippingAmount { get; set; }

    [JsonProperty("subscriber")]
    public SubscriberRequest? Subscriber { get; set; }

    /// <summary>DEPRECATED. Indicates whether the subscription auto-renews after the billing cycles complete.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("auto_renewal")]
    public bool? AutoRenewal { get; set; }

    /// <summary>DEPRECATED. The application context, which customizes the payer experience during the subscription approval process with PayPal.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("application_context")]
    public ApplicationContext? ApplicationContext { get; set; }

    /// <summary>The custom id for the subscription. Can be invoice id.</summary>
    [JsonProperty("custom_id")]
    public string? CustomId { get; set; }

    /// <summary>An inline plan object to customise the subscription. You can override plan level default attributes by providing customised values for the subscription in this object.</summary>
    [JsonProperty("plan")]
    public PlanOverride? Plan { get; set; }

    /// <summary>Merchant's inventory identifier details for the WPS hosted button.</summary>
    [JsonProperty("merchant_inventory")]
    public dynamic? MerchantInventory { get; set; }
}
