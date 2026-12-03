using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>PaymentTokens.ListAsync</c>.</summary>
public class PaymentTokensListOptions
{
    /// <summary>A non-negative, non-zero integer indicating the maximum number of results to return at one time.</summary>
    public int? PageSize { get; set; }

    /// <summary>A non-negative, non-zero integer representing the page of the results.</summary>
    public int? Page { get; set; }

    /// <summary>A boolean indicating total number of items (total_items) and pages (total_pages) are expected to be returned in the response.</summary>
    public bool? TotalRequired { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("page_size", PageSize)
            .Add("page", Page)
            .Add("total_required", TotalRequired)
            .Values;
}
