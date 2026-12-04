using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>WebhookEvents.ListAsync</c>.</summary>
public class WebhookEventsListOptions
{
    /// <summary>The number of webhook event notifications to return in the response.</summary>
    public int? PageSize { get; set; }

    /// <summary>Filters the webhook event notifications in the response to those created on or after this date and time and on or before the <c>end_time</c> value. Both values are in Internet date and time format format. Example: <c>start_time=2013-03-06T11:00:00Z</c>.</summary>
    public string? StartTime { get; set; }

    /// <summary>Filters the webhook event notifications in the response to those created on or after the <c>start_time</c> and on or before this date and time. Both values are in Internet date and time format format. Example: <c>end_time=2013-03-06T11:00:00Z</c>.</summary>
    public string? EndTime { get; set; }

    /// <summary>Filters the response to a single transaction, by ID.</summary>
    public string? TransactionId { get; set; }

    /// <summary>Filters the response to a single event.</summary>
    public string? EventType { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("page_size", PageSize)
            .Add("start_time", StartTime)
            .Add("end_time", EndTime)
            .Add("transaction_id", TransactionId)
            .Add("event_type", EventType)
            .Values;
}
