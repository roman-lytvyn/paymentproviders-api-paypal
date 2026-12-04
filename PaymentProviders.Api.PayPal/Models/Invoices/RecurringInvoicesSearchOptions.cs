using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>RecurringInvoices.SearchAsync</c>.</summary>
public class RecurringInvoicesSearchOptions
{
    /// <summary>A non-zero integer representing the page of the results.</summary>
    public int? Page { get; set; }

    /// <summary>A non-negative, non-zero integer indicating the maximum number of results to return at one time.</summary>
    public int? PageSize { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
