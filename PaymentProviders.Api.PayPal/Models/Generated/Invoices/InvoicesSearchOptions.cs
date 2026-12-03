using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Invoices.SearchAsync</c>.</summary>
public class InvoicesSearchOptions
{
    /// <summary>The page number to be retrieved, for the list of items. So, a combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 invoices. A combination of <c>page=2</c> and <c>page_size=20</c> returns the next 20 invoices.</summary>
    public int? Page { get; set; }

    /// <summary>The page size for the search results.</summary>
    public int? PageSize { get; set; }

    /// <summary>Indicates whether the to show <c>total_pages</c> and <c>total_items</c> in the response.</summary>
    public bool? TotalRequired { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("total_required", TotalRequired)
            .Values;
}
