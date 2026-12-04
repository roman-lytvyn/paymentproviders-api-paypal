using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Refunds a captured payment, by ID. For a full refund, include an empty request body. For a partial refund, include an <c>amount</c> object in the request body.</summary>
public class RefundRequest
{
    /// <summary>The amount to refund. To refund a portion of the captured amount, specify an amount. If amount is not specified, an amount equal to <c>captured amount - previous refunds</c> is refunded. The amount must be a positive number and in the same currency as the one in which the payment was captured.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The API caller-provided external ID. Used to reconcile API caller-initiated transactions with PayPal transactions. Appears in transaction and settlement reports. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("custom_id")]
    public string? CustomId { get; set; }

    /// <summary>The API caller-provided external invoice ID for this order. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>The reason for the refund. Appears in both the payer's transaction history and the emails that the payer receives. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("note_to_payer")]
    public string? NoteToPayer { get; set; }

    /// <summary>Any additional refund instructions to be set during refund payment processing. This object is only applicable to merchants that have been enabled for PayPal Commerce Platform for Marketplaces and Platforms capability. Please speak to your account manager if you want to use this capability.</summary>
    [JsonProperty("payment_instruction")]
    public PaymentInstruction? PaymentInstruction { get; set; }
}
