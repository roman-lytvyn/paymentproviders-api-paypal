using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalWebhooksApi
{
    [Get("/v1/notifications/webhooks")]
    Task<ApiResponse<WebhookList>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/notifications/webhooks")]
    Task<ApiResponse<Webhook>> Create([Body] Webhook? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/notifications/webhooks/{webhookId}")]
    Task<ApiResponse<Webhook>> Get(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v1/notifications/webhooks/{webhookId}")]
    Task<ApiResponse<Webhook>> Update(string webhookId, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v1/notifications/webhooks/{webhookId}")]
    Task<ApiResponse<string>> Delete(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/notifications/webhooks/{webhookId}/event-types")]
    Task<ApiResponse<EventTypeList>> ListEventTypes(string webhookId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/notifications/webhooks-lookup")]
    Task<ApiResponse<WebhookLookupList>> ListLookups([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/notifications/webhooks-lookup")]
    Task<ApiResponse<WebhooksLookup>> CreateLookup([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/notifications/webhooks-lookup/{webhookLookupId}")]
    Task<ApiResponse<WebhooksLookup>> GetLookup(string webhookLookupId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v1/notifications/webhooks-lookup/{webhookLookupId}")]
    Task<ApiResponse<string>> DeleteLookup(string webhookLookupId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/notifications/webhooks-event-types")]
    Task<ApiResponse<EventTypeList>> ListAvailableEventTypes([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/notifications/simulate-event")]
    Task<ApiResponse<PayPalEvent>> SimulateEvent([Body] SimulateEvent? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
