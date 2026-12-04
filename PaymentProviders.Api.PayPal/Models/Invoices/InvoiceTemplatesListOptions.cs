using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>InvoiceTemplates.ListAsync</c>.</summary>
public class InvoiceTemplatesListOptions
{
    /// <summary>The fields to return in the response. Value is <c>all</c> or <c>none</c>. To return only the template name, ID, and default attributes, specify <c>none</c>.</summary>
    public string? Fields { get; set; }

    /// <summary>The page number to be retrieved, for the list of templates. So, a combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 templates. A combination of <c>page=2</c> and <c>page_size=20</c> returns the next 20 templates.</summary>
    public int? Page { get; set; }

    /// <summary>The maximum number of templates to return in the response.</summary>
    public int? PageSize { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("fields", Fields)
            .Add("page", Page)
            .Add("page_size", PageSize)
            .Values;
}
