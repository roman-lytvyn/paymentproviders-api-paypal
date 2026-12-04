using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The list transactions for a subscription request details.</summary>
public class TransactionsList
{
    /// <summary>An array of transactions.</summary>
    [JsonProperty("transactions")]
    public List<Transaction>? Transactions { get; set; }

    /// <summary>The total number of items.</summary>
    [JsonProperty("total_items")]
    public long? TotalItems { get; set; }

    /// <summary>The total number of pages.</summary>
    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
