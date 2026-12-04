using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The breakdown of the amount. Includes total item amount, total tax amount, custom amount, and shipping and discounts, if any.</summary>
public class InvoiceAmountWithBreakdown
{
    /// <summary>The subtotal for all items. Must equal the sum of (<c>items[].unit_amount</c> * <c>items[].quantity</c>) for all items.</summary>
    [JsonProperty("item_total")]
    public Money? ItemTotal { get; set; }

    /// <summary>The discount. Can be an item- or invoice-level discount, or both. Can be applied as a percent or amount. If you provide both amount and percent, amount takes precedent.</summary>
    [JsonProperty("discount")]
    public AggregatedDiscount? Discount { get; set; }

    /// <summary>The aggregated amount of the item and shipping taxes.</summary>
    [JsonProperty("tax_total")]
    public Money? TaxTotal { get; set; }

    /// <summary>The shipping fee for all items. Includes tax on shipping.</summary>
    [JsonProperty("shipping")]
    public ShippingCost? Shipping { get; set; }

    /// <summary>The custom amount to apply to an invoice. If you include a label, you must include a custom amount.</summary>
    [JsonProperty("custom")]
    public CustomAmount? Custom { get; set; }
}
