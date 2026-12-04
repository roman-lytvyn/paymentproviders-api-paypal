using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The sender-provided payout header for a payout request.</summary>
public class SenderBatchHeader
{
    /// <summary>A sender-specified ID number. Tracks the payout in an accounting system. Note: PayPal does not process duplicate payouts. If you specify a <c>sender_batch_id</c> that was used in the last 30 days, the API rejects the request with an error message that shows the duplicate <c>sender_batch_id</c> and includes a HATEOAS link to the original payout with the same <c>sender_batch_id</c>. If you receive an HTTP <c>5nn</c> status code, you can safely retry the request with the same <c>sender_batch_id</c>. The API completes a payment only once for a <c>sender_batch_id</c> that is used within 30 days.</summary>
    [JsonProperty("sender_batch_id")]
    public string? SenderBatchId { get; set; }

    /// <summary>The ID type that identifies the recipient of the payment. For example, <c>EMAIL</c>.</summary>
    [JsonProperty("recipient_type")]
    public string? RecipientType { get; set; }

    /// <summary>The subject line for the email that PayPal sends when payment for a payout item completes. The subject line is the same for all recipients. Value is an alphanumeric string of up to 255 single-byte characters.</summary>
    [JsonProperty("email_subject")]
    public string? EmailSubject { get; set; }

    /// <summary>The email message that PayPal sends when the payout item completes. The message is the same for all recipients.</summary>
    [JsonProperty("email_message")]
    public string? EmailMessage { get; set; }

    /// <summary>The payouts and item-level notes are concatenated in the email. The maximum combined length of the notes is 1000 characters.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }
}
