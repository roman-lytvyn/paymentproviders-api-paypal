using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The cart information.</summary>
public class CartInfo
{
    /// <summary>An array of item details.</summary>
    [JsonProperty("item_details")]
    public List<ItemDetail>? ItemDetails { get; set; }

    /// <summary>Indicates whether the item amount or the shipping amount already includes tax.</summary>
    [JsonProperty("tax_inclusive")]
    public bool? TaxInclusive { get; set; }

    /// <summary>The ID of the invoice. Appears for only PayPal-generated invoices.</summary>
    [JsonProperty("paypal_invoice_id")]
    public string? PaypalInvoiceId { get; set; }
}
