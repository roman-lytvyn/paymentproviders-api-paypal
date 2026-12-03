using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Subscriptions.GetAsync</c>.</summary>
public class SubscriptionsGetOptions
{
    /// <summary>List of fields that are to be returned in the response. Possible value for fields are last_failed_payment and plan.</summary>
    public string? Fields { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("fields", Fields)
            .Values;
}
