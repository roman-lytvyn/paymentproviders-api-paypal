using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payout header that is returned in response to a payout header request. Shows details for an entire payout request.</summary>
public class PayoutBatchHeader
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

    /// <summary>The date and time when processing for the payout was completed, in Internet date and time format.</summary>
    [JsonProperty("time_completed")]
    public string? TimeCompleted { get; set; }

    /// <summary>The date and time when the payout was closed, in Internet date and time format. A payout is considered closed when all items in a batch are processed and the available balance from the temporary hold is released.</summary>
    [JsonProperty("time_closed")]
    public string? TimeClosed { get; set; }

    /// <summary>The original payout header, as provided by the payment sender.</summary>
    [JsonProperty("sender_batch_header")]
    public PayoutSenderBatchHeader? SenderBatchHeader { get; set; }

    /// <summary>The ID to differentiate a PayPal balance-funded transaction from a PayPal treasury-funded transaction.</summary>
    [JsonProperty("funding_source")]
    public string? FundingSource { get; set; }

    /// <summary>The currency and total amount requested for the payouts.</summary>
    [JsonProperty("amount")]
    public Currency? Amount { get; set; }

    /// <summary>The currency and amount of the total estimate for the applicable payouts fees. Initially, the fee is <c>0</c>. The fee is populated after the payout moves to the <c>PROCESSING</c> state.</summary>
    [JsonProperty("fees")]
    public Currency? Fees { get; set; }
}
