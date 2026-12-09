using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The refund details of the invoice. Includes the refund type, date, amount, and method.</summary>
public class RefundDetail
{
    /// <summary>The PayPal refund type. Indicates whether the refund was paid through PayPal or externally in the invoicing flow. The record refund method supports the <c>EXTERNAL</c> refund type. The <c>PAYPAL</c> refund type is supported for backward compatibility.</summary>
    /// <seealso cref="PaymentType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The ID for a PayPal payment transaction. Required for the <c>PAYPAL</c> payment type.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    /// <summary>The date when the invoice was refunded, in Internet date format. For example, <c>2014-02-27</c>.</summary>
    [JsonProperty("refund_date")]
    public string? RefundDate { get; set; }

    /// <summary>The amount to record as refunded. If you omit the amount, the total invoice paid amount is recorded as refunded.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The payment mode or method through which the invoicer can accept the payments.</summary>
    /// <seealso cref="InvoicePaymentMethod"/>
    [JsonProperty("method")]
    public string? Method { get; set; }
}
