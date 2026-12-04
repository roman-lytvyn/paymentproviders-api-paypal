using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The options that the payee or merchant offers to the payer to ship or pick up their items.</summary>
public class ShippingOption
{
    /// <summary>A unique ID that identifies a payer-selected shipping option.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A description that the payer sees, which helps them choose an appropriate shipping option. For example, <c>Free Shipping</c>, <c>USPS Priority Shipping</c>, <c>Expédition prioritaire USPS</c>, or <c>USPS yōuxiān fā huò</c>. Localize this description to the payer's locale.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>A classification for the method of purchase fulfillment.</summary>
    /// <seealso cref="ShippingType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The shipping cost for the selected option.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>If the API request sets <c>selected = true</c>, it represents the shipping option that the payee or merchant expects to be pre-selected for the payer when they first view the <c>shipping.options</c> in the PayPal Checkout experience. As part of the response if a <c>shipping.option</c> contains <c>selected=true</c>, it represents the shipping option that the payer selected during the course of checkout with PayPal. Only one <c>shipping.option</c> can be set to <c>selected=true</c>.</summary>
    [JsonProperty("selected")]
    public bool? Selected { get; set; }
}
