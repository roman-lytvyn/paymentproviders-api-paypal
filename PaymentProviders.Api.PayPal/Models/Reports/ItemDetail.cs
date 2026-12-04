using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The item details.</summary>
public class ItemDetail
{
    /// <summary>An item code that identifies a merchant's goods or service.</summary>
    [JsonProperty("item_code")]
    public string? ItemCode { get; set; }

    /// <summary>The item name.</summary>
    [JsonProperty("item_name")]
    public string? ItemName { get; set; }

    /// <summary>The item description.</summary>
    [JsonProperty("item_description")]
    public string? ItemDescription { get; set; }

    /// <summary>The item options. Describes option choices on the purchase of the item in some detail.</summary>
    [JsonProperty("item_options")]
    public string? ItemOptions { get; set; }

    /// <summary>The number of purchased units of goods or a service.</summary>
    [JsonProperty("item_quantity")]
    public string? ItemQuantity { get; set; }

    /// <summary>The cost for each instance of goods or a service.</summary>
    [JsonProperty("item_unit_price")]
    public Money? ItemUnitPrice { get; set; }

    /// <summary>The amount of the payment for the item.</summary>
    [JsonProperty("item_amount")]
    public Money? ItemAmount { get; set; }

    /// <summary>The reduction in price associated with goods or a service.</summary>
    [JsonProperty("discount_amount")]
    public Money? DiscountAmount { get; set; }

    /// <summary>An increment or decrement to a purchase amount.</summary>
    [JsonProperty("adjustment_amount")]
    public Money? AdjustmentAmount { get; set; }

    /// <summary>The amount of money charged for gift wrapping an item.</summary>
    [JsonProperty("gift_wrap_amount")]
    public Money? GiftWrapAmount { get; set; }

    /// <summary>A rate, expressed in hundreds, that is used to calculate a levy for the purchase of goods or services.</summary>
    [JsonProperty("tax_percentage")]
    public string? TaxPercentage { get; set; }

    /// <summary>An array of tax amounts levied by a government on the purchase of goods or services.</summary>
    [JsonProperty("tax_amounts")]
    public List<ItemDetailTaxAmount>? TaxAmounts { get; set; }

    /// <summary>The delivery cost.</summary>
    [JsonProperty("basic_shipping_amount")]
    public Money? BasicShippingAmount { get; set; }

    /// <summary>The cost for expedited delivery of the goods.</summary>
    [JsonProperty("extra_shipping_amount")]
    public Money? ExtraShippingAmount { get; set; }

    /// <summary>A charge for processing the purchase of goods or services.</summary>
    [JsonProperty("handling_amount")]
    public Money? HandlingAmount { get; set; }

    /// <summary>A charge for guaranteeing the quality of a product or delivery of a product.</summary>
    [JsonProperty("insurance_amount")]
    public Money? InsuranceAmount { get; set; }

    /// <summary>The sum of all factors, item cost, discounts, tax, shipping, and so on, that goes into the cost of an item.</summary>
    [JsonProperty("total_item_amount")]
    public Money? TotalItemAmount { get; set; }

    /// <summary>The invoice number. An alphanumeric string that identifies a billing for a merchant.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>An array of checkout options. Each option has a name and value.</summary>
    [JsonProperty("checkout_options")]
    public List<CheckoutOption>? CheckoutOptions { get; set; }
}
