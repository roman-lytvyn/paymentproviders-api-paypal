using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payout header that is returned in response to a payout header request. Shows details for an entire payout request.</summary>
public class PayoutHeader
{
    /// <summary>The PayPal-generated ID for a payout.</summary>
    [JsonProperty("payout_batch_id")]
    public string? PayoutBatchId { get; set; }

    /// <summary>The PayPal-generated payout status. If the payout passes preliminary checks, the status is <c>PENDING</c>.</summary>
    /// <seealso cref="PayoutBatchStatus"/>
    [JsonProperty("batch_status")]
    public string? BatchStatus { get; set; }

    /// <summary>The date and time when processing for the payout began, in Internet date and time format.</summary>
    [JsonProperty("time_created")]
    public string? TimeCreated { get; set; }

    /// <summary>The original payout header, as provided by the payment sender.</summary>
    [JsonProperty("sender_batch_header")]
    public PayoutSenderBatchHeader? SenderBatchHeader { get; set; }
}
