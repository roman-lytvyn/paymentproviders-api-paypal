using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The refund information.</summary>
public class Refund
{
    /// <summary>The status of the refund.</summary>
    /// <seealso cref="RefundStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The details of the refund status.</summary>
    [JsonProperty("status_details")]
    public RefundStatusDetails? StatusDetails { get; set; }

    /// <summary>The PayPal-generated ID for the refund.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The amount that the payee refunded to the payer.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The API caller-provided external invoice number for this order. Appears in both the payer's transaction history and the emails that the payer receives.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>The API caller-provided external ID. Used to reconcile API caller-initiated transactions with PayPal transactions. Appears in transaction and settlement reports.</summary>
    [JsonProperty("custom_id")]
    public string? CustomId { get; set; }

    /// <summary>Reference ID issued for the card transaction. This ID can be used to track the transaction across processors, card brands and issuing banks.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>The reason for the refund. Appears in both the payer's transaction history and the emails that the payer receives.</summary>
    [JsonProperty("note_to_payer")]
    public string? NoteToPayer { get; set; }

    /// <summary>The breakdown of the refund.</summary>
    [JsonProperty("seller_payable_breakdown")]
    public RefundSellerPayableBreakdown? SellerPayableBreakdown { get; set; }

    /// <summary>The details associated with the merchant for this transaction.</summary>
    [JsonProperty("payer")]
    public PayeeBase? Payer { get; set; }

    /// <summary>The buyer context for the refund transaction.</summary>
    [JsonProperty("buyer_context")]
    public BuyerContext? BuyerContext { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }

    /// <summary>The date and time when the transaction occurred, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the transaction was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }
}
