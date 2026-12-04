using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The discount. Can be an item- or invoice-level discount, or both. Can be applied as a percent or amount. If you provide both amount and percent, amount takes precedent.</summary>
public class AggregatedDiscount
{
    /// <summary>The discount as a percent or amount at invoice level. The invoice discount amount is subtracted from the item total.</summary>
    [JsonProperty("invoice_discount")]
    public Discount? InvoiceDiscount { get; set; }

    /// <summary>The discount as a percent or amount at item level. The item discount amount is subtracted from each item amount.</summary>
    [JsonProperty("item_discount")]
    public Money? ItemDiscount { get; set; }
}
