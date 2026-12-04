using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The search response information.</summary>
public class SearchResponse
{
    /// <summary>An array of transaction detail objects.</summary>
    [JsonProperty("transaction_details")]
    public List<TransactionDetail>? TransactionDetails { get; set; }

    /// <summary>The merchant account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>The start date and time.</summary>
    [JsonProperty("start_date")]
    public string? StartDate { get; set; }

    /// <summary>The end date and time or the last date when the data can be served.</summary>
    [JsonProperty("end_date")]
    public string? EndDate { get; set; }

    /// <summary>The date and time when the data was last refreshed.</summary>
    [JsonProperty("last_refreshed_datetime")]
    public string? LastRefreshedDatetime { get; set; }

    /// <summary>A zero-relative index of transactions.</summary>
    [JsonProperty("page")]
    public long? Page { get; set; }

    /// <summary>The total number of transactions as an integer beginning with the specified <c>page</c> in the full result and not just in this response.</summary>
    [JsonProperty("total_items")]
    public long? TotalItems { get; set; }

    /// <summary>The total number of pages, as an <c>integer</c>, when the <c>total_items</c> is divided into pages of the specified <c>page_size</c>.</summary>
    [JsonProperty("total_pages")]
    public long? TotalPages { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
