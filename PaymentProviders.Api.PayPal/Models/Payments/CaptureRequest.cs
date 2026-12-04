using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Captures either a portion or the full authorized amount of an authorized payment.</summary>
public class CaptureRequest
{
    /// <summary>The API caller-provided external invoice number for this order. Appears in both the payer's transaction history and the emails that the payer receives.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>An informational note about this settlement. Appears in both the payer's transaction history and the emails that the payer receives.</summary>
    [JsonProperty("note_to_payer")]
    public string? NoteToPayer { get; set; }

    /// <summary>The amount to capture. To capture a portion of the full authorized amount, specify an amount. If amount is not specified, the full authorized amount is captured. The amount must be a positive number and in the same currency as the authorization against which the payment is being captured.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>Indicates whether you can make additional captures against the authorized payment. Set to <c>true</c> if you do not intend to capture additional payments against the authorization. Set to <c>false</c> if you intend to capture additional payments against the authorization.</summary>
    [JsonProperty("final_capture")]
    public bool? FinalCapture { get; set; }

    /// <summary>Any additional payment instructions to be consider during payment processing. This processing instruction is applicable for Capturing an order or Authorizing an Order.</summary>
    [JsonProperty("payment_instruction")]
    public PaymentInstruction? PaymentInstruction { get; set; }

    /// <summary>The payment descriptor on the payer's account statement.</summary>
    [JsonProperty("soft_descriptor")]
    public string? SoftDescriptor { get; set; }
}
