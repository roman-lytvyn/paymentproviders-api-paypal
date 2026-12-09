using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment details of the invoice. Includes payment type, method, date, discount, and transaction type.</summary>
public class PaymentDetail
{
    /// <summary>The payment type in an invoicing flow which can be PayPal or an external cash or check payment.</summary>
    /// <seealso cref="PaymentType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The ID for a PayPal payment transaction. Required for the <c>PAYPAL</c> payment type.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The date when the invoice was paid, in Internet date and time format. For example, *yyyy*-*MM*-*dd* *z*.</summary>
    [JsonProperty("payment_date")]
    public string? PaymentDate { get; set; }

    /// <summary>The date-time when the invoice was paid. For example, *yyyy*-*MM*-*dd* *T* *HH*: *mm*: *ss* *z*. The time zone will be UTC.</summary>
    [JsonProperty("payment_date_time")]
    public string? PaymentDateTime { get; set; }

    /// <summary>The payment mode or method through which the invoicer can accept the payments.</summary>
    /// <seealso cref="InvoicePaymentMethod"/>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>A note associated with an external cash or check payment.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The payment amount to record against the invoice. If you omit this parameter, the total invoice amount is marked as paid. This amount cannot exceed the amount due.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The recipient's shipping information. Includes the user's contact information, which includes name and address.</summary>
    [JsonProperty("shipping_info")]
    public ContactNameAddress? ShippingInfo { get; set; }
}
