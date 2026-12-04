using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Trackers.ListAsync</c>.</summary>
public class TrackersListOptions
{
    /// <summary>Filters the tracking information that appears in the response by a tracking number.</summary>
    public string? TrackingNumber { get; set; }

    /// <summary>Encrypted PayPal Account ID of the buyer or seller.</summary>
    public string? AccountId { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("tracking_number", TrackingNumber)
            .Add("account_id", AccountId)
            .Values;
}
