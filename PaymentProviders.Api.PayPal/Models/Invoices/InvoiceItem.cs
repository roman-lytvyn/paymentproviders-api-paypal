using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An array of invoice line item information. The maximum items for an invoice is <c>100</c>.</summary>
public class InvoiceItem
{
    /// <summary>The ID of the invoice line item.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The item name for the invoice line item.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The item description for the invoice line item.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The quantity of the item that the invoicer provides to the payer. Value is from <c>-1000000</c> to <c>1000000</c>. Supports up to five decimal places.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>The unit price of the item. This does not include tax and discount. Value is from <c>-1000000</c> to <c>1000000</c>. Supports up to two decimal places.</summary>
    [JsonProperty("unit_amount")]
    public Money? UnitAmount { get; set; }

    /// <summary>The tax associated with the item. The tax amount is added to the item total. Value is from <c>0</c> to <c>100</c>. Supports up to five decimal places.</summary>
    [JsonProperty("tax")]
    public Tax? Tax { get; set; }

    /// <summary>The date when the item or service was provided, in Internet date and time format. For example, *yyyy*-*MM*-*dd*T*z*.</summary>
    [JsonProperty("item_date")]
    public string? ItemDate { get; set; }

    /// <summary>The discount as a percent or amount at invoice level. The invoice discount amount is subtracted from the item total.</summary>
    [JsonProperty("discount")]
    public Discount? Discount { get; set; }

    /// <summary>The unit of measure for the invoiced item. For <c>AMOUNT</c> the <c>unit_amount</c> and <c>quantity</c> are not shown on the invoice. Note: If your specify different <c>unit_of_measure</c> values for the same invoice, the invoice uses the first value.</summary>
    /// <seealso cref="UnitOfMeasure"/>
    [JsonProperty("unit_of_measure")]
    public string? UnitOfMeasure { get; set; }
}
