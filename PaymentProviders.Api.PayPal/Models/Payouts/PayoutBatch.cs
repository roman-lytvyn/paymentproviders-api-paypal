using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The PayPal-generated batch status.</summary>
public class PayoutBatch
{
    /// <summary>The total number of items in the full result list.</summary>
    [JsonProperty("total_items")]
    public long? TotalItems { get; set; }

    /// <summary>The total number of pages.</summary>
    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    /// <summary>A payout header. Includes the generated payout status.</summary>
    [JsonProperty("batch_header")]
    public PayoutBatchHeader? BatchHeader { get; set; }

    /// <summary>An array of individual items.</summary>
    [JsonProperty("items")]
    public List<PayoutBatchItems>? Items { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
