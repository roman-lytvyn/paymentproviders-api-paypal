using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The order details.</summary>
public class Order
{
    /// <summary>The date and time when the transaction occurred, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the transaction was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>The ID of the order.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The payment source used to fund the payment.</summary>
    [JsonProperty("payment_source")]
    public PaymentSourceResponse? PaymentSource { get; set; }

    /// <summary>The intent to either capture payment immediately or authorize a payment for an order after order creation.</summary>
    /// <seealso cref="CheckoutPaymentIntent"/>
    [JsonProperty("intent")]
    public string? Intent { get; set; }

    /// <summary>The instruction to process an order.</summary>
    [JsonProperty("processing_instruction")]
    public string? ProcessingInstruction { get; set; }

    /// <summary>DEPRECATED. The customer is also known as the payer. The Payer object was intended to only be used with the <c>payment_source.paypal</c> object. In order to make this design more clear, the details in the <c>payer</c> object are now available under <c>payment_source.paypal</c>. Please use <c>payment_source.paypal</c>. DEPRECATED See Since Version payment_source.paypal 2.9</summary>
    [JsonProperty("payer")]
    public Payer? Payer { get; set; }

    /// <summary>An array of purchase units. Each purchase unit establishes a contract between a customer and merchant. Each purchase unit represents either a full or partial order that the customer intends to purchase from the merchant.</summary>
    [JsonProperty("purchase_units")]
    public List<PurchaseUnit>? PurchaseUnits { get; set; }

    /// <summary>The order status.</summary>
    /// <seealso cref="OrderStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>An array of request-related HATEOAS links. To complete payer approval, use the <c>approve</c> link to redirect the payer. The API caller has 6 hours (default setting, this which can be changed by your account manager to 24/48/72 hours to accommodate your use case) from the time the order is created, to redirect your payer. Once redirected, the API caller has 6 hours for the payer to approve the order and either authorize or capture the order. If you are not using the PayPal JavaScript SDK to initiate PayPal Checkout (in context) ensure that you include <c>application_context.return_url</c> is specified or you will get "We're sorry, Things don't appear to be working at the moment" after the payer approves the payment.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
