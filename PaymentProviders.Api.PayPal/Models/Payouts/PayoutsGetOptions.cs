using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Payouts.GetAsync</c>.</summary>
public class PayoutsGetOptions
{
    /// <summary>Shows details for only the specified fields.</summary>
    public string? Fields { get; set; }

    /// <summary>A non-zero integer representing the page of the results.</summary>
    public int? Page { get; set; }

    /// <summary>The maximum number of results to return at one time. Value is a non-negative, non-zero integer. If the user chooses pagination, the maximum page is <c>1000</c>.</summary>
    public int? PageSize { get; set; }

    /// <summary>Indicates whether to show the total items and total pages count in the response.</summary>
    public bool? TotalRequired { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("fields", Fields)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Add("total_required", TotalRequired)
            .Values;
}
