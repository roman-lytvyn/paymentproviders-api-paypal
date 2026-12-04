using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Plans.ListAsync</c>.</summary>
public class PlansListOptions
{
    /// <summary>Filters the response by a Product ID.</summary>
    public string? ProductId { get; set; }

    /// <summary>The number of items to return in the response.</summary>
    public int? PageSize { get; set; }

    /// <summary>A non-zero integer which is the start index of the entire list of items to return in the response. The combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 items. The combination of <c>page=2</c> and <c>page_size=20</c> returns the next 20 items.</summary>
    public int? Page { get; set; }

    /// <summary>Indicates whether to show the total count in the response.</summary>
    public bool? TotalRequired { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("product_id", ProductId)
            .Add("page_size", PageSize)
            .Add("page", Page)
            .Add("total_required", TotalRequired)
            .Values;
}
