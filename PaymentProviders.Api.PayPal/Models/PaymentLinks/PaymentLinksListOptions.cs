using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>PaymentLinks.ListAsync</c>.</summary>
public class PaymentLinksListOptions
{
    /// <summary>A non-negative, non-zero integer indicating the maximum number of results to return at one time. This parameter must only be provided on initial request and not combined with <c>page_token</c>.</summary>
    public int? PageSize { get; set; }

    /// <summary>An opaque value representing the page to navigate to.</summary>
    public string? PageToken { get; set; }

    /// <summary>A boolean indicating total number of items and pages are expected to be returned in the response.</summary>
    public bool? TotalRequired { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("page_size", PageSize)
            .Add("page_token", PageToken)
            .Add("total_required", TotalRequired)
            .Values;
}
