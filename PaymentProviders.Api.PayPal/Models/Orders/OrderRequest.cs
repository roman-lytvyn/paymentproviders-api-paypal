using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The order request details.</summary>
public class OrderRequest
{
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

    /// <summary>An array of purchase units. Each purchase unit establishes a contract between a payer and the payee. Each purchase unit represents either a full or partial order that the payer intends to purchase from the payee.</summary>
    [JsonProperty("purchase_units")]
    public List<PurchaseUnitRequest>? PurchaseUnits { get; set; }

    /// <summary>The payment source definition.</summary>
    [JsonProperty("payment_source")]
    public PaymentSource? PaymentSource { get; set; }

    /// <summary>Customize the payer experience during the approval process for the payment with PayPal.</summary>
    [JsonProperty("application_context")]
    public OrderApplicationContext? ApplicationContext { get; set; }
}
