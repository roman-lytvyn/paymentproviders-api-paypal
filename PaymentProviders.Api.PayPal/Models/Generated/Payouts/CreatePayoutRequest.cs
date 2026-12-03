using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The create payout request.</summary>
public class CreatePayoutRequest
{
    /// <summary>The sender-provided payout header for a payout request.</summary>
    [JsonProperty("sender_batch_header")]
    public SenderBatchHeader? SenderBatchHeader { get; set; }

    /// <summary>An array of individual payout items.</summary>
    [JsonProperty("items")]
    public List<PayoutItemRequest>? Items { get; set; }
}
