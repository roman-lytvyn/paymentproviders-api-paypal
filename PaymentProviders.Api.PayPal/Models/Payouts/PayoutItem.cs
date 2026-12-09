using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payout item status and other details. A <c>payout_item_id</c> helps you identify denied payments. If a payment is denied, you can use the <c>payout_item_id</c> to identify the payment even if it lacks a <c>transaction_id</c>.</summary>
public class PayoutItem
{
    /// <summary>The ID for the payout item. Visible when you show details for a payout.</summary>
    [JsonProperty("payout_item_id")]
    public string? PayoutItemId { get; set; }

    /// <summary>The PayPal-generated ID for the transaction.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>The unique PayPal-generated common ID that links the sender- and receiver-side transactions. Used for tracking.</summary>
    [JsonProperty("activity_id")]
    public string? ActivityId { get; set; }

    /// <summary>The item transaction status. Note: For <c>POST/v1/payments/payouts-item/{payout_item_id}/cancel</c>, the only possible <c>transaction_status</c> value is <c>RETURNED</c>.</summary>
    /// <seealso cref="PayoutTransactionStatus"/>
    [JsonProperty("transaction_status")]
    public string? TransactionStatus { get; set; }

    /// <summary>The estimate for the payout fee. Initially, the fee is <c>0</c>. The fee is populated after the item moves to the <c>PENDING</c> state</summary>
    [JsonProperty("payout_item_fee")]
    public Currency? PayoutItemFee { get; set; }

    /// <summary>The PayPal-generated ID for the payout batch.</summary>
    [JsonProperty("payout_batch_id")]
    public string? PayoutBatchId { get; set; }

    /// <summary>A sender-specified ID. Tracks the payout in an accounting system. Should be unique within 30 days.</summary>
    [JsonProperty("sender_batch_id")]
    public string? SenderBatchId { get; set; }

    /// <summary>The sender-provided information for the payout item.</summary>
    [JsonProperty("payout_item")]
    public PayoutItemDetail? PayoutItemValue { get; set; }

    /// <summary>The currency conversion applicable for this payout item.</summary>
    [JsonProperty("currency_conversion")]
    public PayoutCurrencyConversion? CurrencyConversion { get; set; }

    /// <summary>The date and time when this item was last processed, in Internet date and time format.</summary>
    [JsonProperty("time_processed")]
    public string? TimeProcessed { get; set; }

    /// <summary>The error details.</summary>
    [JsonProperty("errors")]
    public PayPalErrorInfo? Errors { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
