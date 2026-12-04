using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Products.ListAsync</c>.</summary>
public class ProductsListOptions
{
    /// <summary>The number of items to return in the response.</summary>
    public int? PageSize { get; set; }

    /// <summary>A non-zero integer which is the start index of the entire list of items that are returned in the response. So, the combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 items. The combination of <c>page=2</c> and <c>page_size=20</c> returns the next 20 items.</summary>
    public int? Page { get; set; }

    /// <summary>Indicates whether to show the total items and total pages in the response.</summary>
    public bool? TotalRequired { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("page_size", PageSize)
            .Add("page", Page)
            .Add("total_required", TotalRequired)
            .Values;
}
