using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Webhook events of the PayPal Webhooks Management API.</summary>
public sealed partial class WebhookEventsService
{
    private readonly PayPalTransport _transport;

    internal WebhookEventsService(PayPalTransport transport) => _transport = transport;

    /// <summary>List event notifications. Lists webhooks event notifications. Use query parameters to filter the response.</summary>
    public Task<PayPalResponse<EventList>> ListAsync(WebhookEventsListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show event notification details. Shows details for a webhooks event notification, by ID.</summary>
    public Task<PayPalResponse<PayPalEvent>> GetAsync(string eventId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.Get(eventId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Resend event notification. Resends a webhook event notification, by ID. Any pending notifications are not resent.</summary>
    public Task<PayPalResponse<PayPalEvent>> ResendAsync(string eventId, EventResend? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhookEventsApi.Resend(eventId, request, _transport.Headers(requestOptions), cancellationToken));
}
