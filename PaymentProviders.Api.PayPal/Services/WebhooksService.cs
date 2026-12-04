using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Webhooks of the PayPal Webhooks Management API.</summary>
public sealed partial class WebhooksService
{
    private readonly PayPalTransport _transport;

    internal WebhooksService(PayPalTransport transport) => _transport = transport;

    /// <summary>List webhooks. Lists webhooks for an app.</summary>
    public Task<PayPalResponse<WebhookList>> ListAsync(WebhooksListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create webhook. Subscribes your webhook listener to events.</summary>
    public Task<PayPalResponse<Webhook>> CreateAsync(Webhook? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show webhook details. Shows details for a webhook, by ID.</summary>
    public Task<PayPalResponse<Webhook>> GetAsync(string webhookId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Get(webhookId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update webhook. Updates a webhook to replace webhook fields with new values. Supports only the <c>replace</c> operation. Pass a <c>json_patch</c> object with <c>replace</c> operation and <c>path</c>, which is <c>/url</c> for a URL or <c>/event_types</c> for events. The <c>value</c> is either the URL or a list of events.</summary>
    public Task<PayPalResponse<Webhook>> UpdateAsync(string webhookId, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.Update(webhookId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete webhook. Deletes a webhook, by ID.</summary>
    public Task<PayPalResponse> DeleteAsync(string webhookId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebhooksApi.Delete(webhookId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List event subscriptions for webhook. Lists event subscriptions for a webhook, by ID.</summary>
    public Task<PayPalResponse<EventTypeList>> ListEventTypesAsync(string webhookId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.ListEventTypes(webhookId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List webhook lookups. Lists webhook lookups.</summary>
    public Task<PayPalResponse<WebhookLookupList>> ListLookupsAsync(PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.ListLookups(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create webhook lookup. Creates a webhook lookup. A webhook lookup ties the API caller's REST API app to the subject account (or, if no subject is specified, to the API caller's account). If a webhook event is generated for an event that is tied to the account but not to a particular REST API app (for example, payments initiated with the NVP/SOAP APIs or through the user interface on PayPal.com), those webhook events will treated as if they were intended for the REST API app registered in the webhook lookup instead. Webhook events will then be delivered to any webhooks registered to that REST API app.</summary>
    public Task<PayPalResponse<WebhooksLookup>> CreateLookupAsync(PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.CreateLookup(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show webhook lookup details. Shows details for a webhook lookup, by ID.</summary>
    public Task<PayPalResponse<WebhooksLookup>> GetLookupAsync(string webhookLookupId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.GetLookup(webhookLookupId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete webhook lookup. Deletes a webhook lookup, by ID.</summary>
    public Task<PayPalResponse> DeleteLookupAsync(string webhookLookupId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebhooksApi.DeleteLookup(webhookLookupId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List available events. Lists available events to which any webhook can subscribe. For a list of supported events, see Webhook event names.</summary>
    public Task<PayPalResponse<EventTypeList>> ListAvailableEventTypesAsync(PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.ListAvailableEventTypes(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Simulate webhook event. Simulates a webhook event. In the JSON request body, specify a sample payload. You need to subscribe to the following webhook events for Pay upon Invoice: Event Trigger <c>PAYMENT.CAPTURE.COMPLETED</c> A payment capture completes. <c>PAYMENT.CAPTURE.DENIED</c> A payment capture is denied. <c>CHECKOUT.PAYMENT-APPROVAL.REVERSED</c> PayPal reverses a payment capture.</summary>
    public Task<PayPalResponse<PayPalEvent>> SimulateEventAsync(SimulateEvent? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebhooksApi.SimulateEvent(request, _transport.Headers(requestOptions), cancellationToken));
}
