using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalWebhookEventsApi
{
    [Get("/v1/notifications/webhooks-events")]
    Task<ApiResponse<EventList>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/notifications/webhooks-events/{eventId}")]
    Task<ApiResponse<PayPalEvent>> Get(string eventId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/notifications/webhooks-events/{eventId}/resend")]
    Task<ApiResponse<PayPalEvent>> Resend(string eventId, [Body] EventResend? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
