using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The information about the disputed transaction.</summary>
public class TransactionInfo
{
    /// <summary>The ID, as seen by the customer, for this transaction.</summary>
    [JsonProperty("buyer_transaction_id")]
    public string? BuyerTransactionId { get; set; }

    /// <summary>The ID, as seen by the merchant, for this transaction.</summary>
    [JsonProperty("seller_transaction_id")]
    public string? SellerTransactionId { get; set; }

    /// <summary>The ID, as seen by the partner, for this transaction.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The date and time when the transaction was created, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The transaction status.</summary>
    /// <seealso cref="TransactionInfoTransactionStatus"/>
    [JsonProperty("transaction_status")]
    public string? TransactionStatus { get; set; }

    /// <summary>The gross amount of the transaction.</summary>
    [JsonProperty("gross_amount")]
    public Money? GrossAmount { get; set; }

    /// <summary>The gross asset of the transaction.</summary>
    [JsonProperty("gross_asset")]
    public Cryptocurrency? GrossAsset { get; set; }

    /// <summary>The ID of the invoice for the payment.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumber { get; set; }

    /// <summary>A free-text field that is entered by the merchant during checkout.</summary>
    [JsonProperty("custom")]
    public string? Custom { get; set; }

    /// <summary>The details for the customer who funds the payment. For example, the customer's first name, last name, and email address.</summary>
    [JsonProperty("buyer")]
    public Buyer? Buyer { get; set; }

    /// <summary>The details for the merchant who receives the funds and fulfills the order. For example, merchant ID, and contact email address.</summary>
    [JsonProperty("seller")]
    public Seller? Seller { get; set; }

    /// <summary>An array of items that were purchased as part of the transaction.</summary>
    [JsonProperty("items")]
    public List<ItemInfo>? Items { get; set; }

    [JsonProperty("payment_processor")]
    public object? PaymentProcessor { get; set; }
}
