using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Orders.GetAsync</c>.</summary>
public class OrdersGetOptions
{
    /// <summary>A comma-separated list of fields that should be returned for the order. Valid filter field is <c>payment_source</c>.</summary>
    public string? Fields { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("fields", Fields)
            .Values;
}
