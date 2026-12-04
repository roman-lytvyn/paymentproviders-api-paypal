using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The line items for this purchase. If your merchant account has been configured for Level 3 processing this field will be passed to the processor on your behalf.</summary>
public class LineItem
{
    /// <summary>The item name or title.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The item quantity. Must be a whole number.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>The detailed item description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The stock keeping unit (SKU) for the item.</summary>
    [JsonProperty("sku")]
    public string? Sku { get; set; }

    /// <summary>The URL to the item being purchased. Visible to buyer and used in buyer experiences.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>The URL of the item's image. Supported image formats: JPEG (.jpg, .jpeg), PNG (.png), GIF (.gif).</summary>
    [JsonProperty("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>The Universal Product Code of the item.</summary>
    [JsonProperty("upc")]
    public UniversalProductCode? Upc { get; set; }

    /// <summary>Metadata for merchant-managed recurring billing plans. Valid only during the saved payment method token or billing agreement creation.</summary>
    [JsonProperty("billing_plan")]
    public OrderBillingPlan? BillingPlan { get; set; }

    /// <summary>The item price or rate per unit. Must equal <c>unit_amount * quantity</c> for all items. <c>unit_amount.value</c> can not be a negative number.</summary>
    [JsonProperty("unit_amount")]
    public Money? UnitAmount { get; set; }

    /// <summary>The item tax for each unit. Must equal <c>tax * quantity</c> for all items. <c>tax.value</c> can not be a negative number.</summary>
    [JsonProperty("tax")]
    public Money? Tax { get; set; }

    /// <summary>Code used to classify items purchased and track the total amount spent across various categories of products and services. Different corporate purchasing organizations may use different standards, but the United Nations Standard Products and Services Code (UNSPSC) is frequently used.</summary>
    [JsonProperty("commodity_code")]
    public string? CommodityCode { get; set; }

    /// <summary>Use this field to break down the discount amount included in the total purchase amount. The value provided here will not add to the total purchase amount. The value cannot be negative.</summary>
    [JsonProperty("discount_amount")]
    public Money? DiscountAmount { get; set; }

    /// <summary>The subtotal for all items. Must equal the sum of (items[].unit_amount * items[].quantity) for all items. item_total.value can not be a negative number.</summary>
    [JsonProperty("total_amount")]
    public Money? TotalAmount { get; set; }

    /// <summary>Unit of measure is a standard used to express the magnitude of a quantity in international trade. Most commonly used (but not limited to) examples are: Acre (ACR), Ampere (AMP), Centigram (CGM), Centimetre (CMT), Cubic inch (INQ), Cubic metre (MTQ), Fluid ounce (OZA), Foot (FOT), Hour (HUR), Item (ITM), Kilogram (KGM), Kilometre (KMT), Kilowatt (KWT), Liquid gallon (GLL), Liter (LTR), Pounds (LBS), Square foot (FTK).</summary>
    [JsonProperty("unit_of_measure")]
    public string? UnitOfMeasure { get; set; }
}
