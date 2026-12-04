using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Trackers.GetAsync</c>.</summary>
public class TrackersGetOptions
{
    /// <summary>Encrypted PayPal Account ID of the buyer or seller.</summary>
    public string? AccountId { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("account_id", AccountId)
            .Values;
}
