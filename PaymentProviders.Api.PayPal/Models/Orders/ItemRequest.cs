using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for the items to be purchased.</summary>
public class ItemRequest
{
    /// <summary>The item name or title. This field supports up to 3000 characters, but any content beyond 127 characters (including spaces) will be truncated. The 127 character limit is reflected in the response representation of this field .</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The item price or rate per unit. If you specify <c>unit_amount</c>, <c>purchase_units[].amount.breakdown.item_total</c> is required. Must equal <c>unit_amount * quantity</c> for all items. <c>unit_amount.value</c> can not be a negative number.</summary>
    [JsonProperty("unit_amount")]
    public Money? UnitAmount { get; set; }

    /// <summary>The item tax for each unit. If <c>tax</c> is specified, <c>purchase_units[].amount.breakdown.tax_total</c> is required. Must equal <c>tax * quantity</c> for all items. <c>tax.value</c> can not be a negative number.</summary>
    [JsonProperty("tax")]
    public Money? Tax { get; set; }

    /// <summary>The item quantity. Must be a whole number.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>This field supports up to 4000 characters, but any content beyond 2048 characters (including spaces) will be truncated. The 2048 character limit is reflected in the response representation of this field .</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The stock keeping unit (SKU) for the item.</summary>
    [JsonProperty("sku")]
    public string? Sku { get; set; }

    /// <summary>The URL to the item being purchased. Visible to buyer and used in buyer experiences.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>The item category type.</summary>
    /// <seealso cref="ItemRequestCategory"/>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>The URL of the item's image. Supported image formats: JPEG (.jpg, .jpeg), PNG (.png), GIF (.gif).</summary>
    [JsonProperty("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>The Universal Product Code of the item.</summary>
    [JsonProperty("upc")]
    public UniversalProductCode? Upc { get; set; }

    /// <summary>Metadata for merchant-managed recurring billing plans. Valid only during the saved payment method token or billing agreement creation.</summary>
    [JsonProperty("billing_plan")]
    public OrderBillingPlan? BillingPlan { get; set; }
}
