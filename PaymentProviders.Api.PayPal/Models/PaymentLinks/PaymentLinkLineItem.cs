using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>List of individual item in payment resource.</summary>
public class PaymentLinkLineItem
{
    /// <summary>The product or service name displayed to customers during checkout.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Your internal identifier for this product.</summary>
    [JsonProperty("product_id")]
    public string? ProductId { get; set; }

    /// <summary>Detailed information about the product or service shown to customers during checkout. Use this to provide additional context, specifications, or terms.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The price per unit of this item, including the numeric value and currency code.</summary>
    [JsonProperty("unit_amount")]
    public Money? UnitAmount { get; set; }

    /// <summary>Taxes applied to this item. Tax is displayed separately to customers during checkout.</summary>
    [JsonProperty("taxes")]
    public List<PaymentLinkTax>? Taxes { get; set; }

    /// <summary>Shipping fee for this item. Shipping fee is displayed separately to customers during checkout.</summary>
    [JsonProperty("shipping")]
    public List<Shipping>? Shipping { get; set; }

    /// <summary>Prompts customers for a shipping address during checkout for this item. Set to true for physical goods that require delivery, false for digital goods.</summary>
    [JsonProperty("collect_shipping_address")]
    public bool? CollectShippingAddress { get; set; }

    /// <summary>Label for a custom field to collect additional information from customers about this item (e.g., "Engraving text" or "Special instructions"). Can be set as mandatory.</summary>
    [JsonProperty("customer_notes")]
    public List<CustomerNote>? CustomerNotes { get; set; }

    /// <summary>Product variants such as size, color, or material presented to customers during checkout. Each variant (e.g., "Size") can have up to 10 options (e.g., "S", "M", "L", "XL"). Supports up to 5 variants total. One variant can be designated as primary to enable different prices per option.</summary>
    [JsonProperty("variants")]
    public Variants? Variants { get; set; }

    /// <summary>Allows customers to change the quantity of this item during checkout.</summary>
    [JsonProperty("adjustable_quantity")]
    public AdjustableQuantity? AdjustableQuantity { get; set; }
}
