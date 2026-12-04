using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Invoices.ListAsync</c>.</summary>
public class InvoicesListOptions
{
    /// <summary>The page number to be retrieved, for the list of items. So, a combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 invoices. A combination of <c>page=2</c> and <c>page_size=20</c> returns the next 20 invoices.</summary>
    public int? Page { get; set; }

    /// <summary>The maximum number of invoices to return in the response.</summary>
    public int? PageSize { get; set; }

    /// <summary>Indicates whether the to show <c>total_pages</c> and <c>total_items</c> in the response.</summary>
    public bool? TotalRequired { get; set; }

    /// <summary>A comma-separated list of additional fields to return, if available.</summary>
    public string? Fields { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("total_required", TotalRequired)
            .Add("fields", Fields)
            .Values;
}
