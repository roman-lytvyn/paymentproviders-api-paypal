using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Payer confirms the intent to pay for the Order using the provided payment source.</summary>
public class ConfirmOrderRequest
{
    /// <summary>The payment source definition.</summary>
    [JsonProperty("payment_source")]
    public PaymentSource? PaymentSource { get; set; }

    /// <summary>The instruction to process an order.</summary>
    [JsonProperty("processing_instruction")]
    public string? ProcessingInstruction { get; set; }

    /// <summary>Customizes the payer confirmation experience.</summary>
    [JsonProperty("application_context")]
    public OrderConfirmApplicationContext? ApplicationContext { get; set; }
}
