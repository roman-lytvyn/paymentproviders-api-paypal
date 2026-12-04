using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Disputes.ListAsync</c>.</summary>
public class DisputesListOptions
{
    /// <summary>DEPRECATED. Please check the alternate field create_time_after. Filters the disputes in the response by a creation date and time. The start time must be within the last 180 days. Value is in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>. You can specify either but not both the <c>start_time</c> and <c>disputed_transaction_id</c> query parameters.</summary>
    [System.Obsolete("Deprecated by PayPal.")]
    public string? StartTime { get; set; }

    /// <summary>Filters the disputes in the response by a transaction, by ID. You can specify either but not both the <c>start_time</c> and <c>disputed_transaction_id</c> query parameter.</summary>
    public string? DisputedTransactionId { get; set; }

    /// <summary>The page number of the results, as a non-zero integer. Enables you to search by page number. Use in combination with the <c>page_size</c>.</summary>
    public int? Page { get; set; }

    /// <summary>Limits the number of disputes in the response to this value.</summary>
    public int? PageSize { get; set; }

    /// <summary>DEPRECATED. Please check the alternate field page. The token that describes the next page of results to fetch. The list disputes call returns this token in the HATEOAS links in the response.</summary>
    [System.Obsolete("Deprecated by PayPal.")]
    public string? NextPageToken { get; set; }

    /// <summary>Filters the disputes in the response by a state. Separate multiple values with a comma (<c>,</c>). When you specify more than one dispute_state, the response lists disputes that belong to any of the specified dispute_state.</summary>
    public string? DisputeState { get; set; }

    /// <summary>The date and time when the dispute was created, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    public string? CreateTimeBefore { get; set; }

    /// <summary>The date and time when the dispute was created, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    public string? CreateTimeAfter { get; set; }

    /// <summary>The date and time when the dispute was last updated, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>. update_time_before must be within the last 180 days and the default is the current time.</summary>
    public string? UpdateTimeBefore { get; set; }

    /// <summary>The date and time when the dispute was last updated, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>. update_time_after must be within the last 180 days and the default is the maximum time (180 days) supported.</summary>
    public string? UpdateTimeAfter { get; set; }

#pragma warning disable CS0618
    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("start_time", StartTime)
            .Add("disputed_transaction_id", DisputedTransactionId)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("next_page_token", NextPageToken)
            .Add("dispute_state", DisputeState)
            .Add("create_time_before", CreateTimeBefore)
            .Add("create_time_after", CreateTimeAfter)
            .Add("update_time_before", UpdateTimeBefore)
            .Add("update_time_after", UpdateTimeAfter)
            .Values;
#pragma warning restore CS0618
}
