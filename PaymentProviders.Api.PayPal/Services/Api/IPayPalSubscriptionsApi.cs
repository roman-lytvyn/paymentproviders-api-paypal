using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalSubscriptionsApi
{
    [Get("/v1/billing/subscriptions")]
    Task<ApiResponse<SubscriptionCollection>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/subscriptions")]
    Task<ApiResponse<Subscription>> Create([Body] SubscriptionRequestPost? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/billing/subscriptions/{id}")]
    Task<ApiResponse<Subscription>> Get(string id, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v1/billing/subscriptions/{id}")]
    Task<ApiResponse<string>> Patch(string id, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/subscriptions/{id}/revise")]
    Task<ApiResponse<SubscriptionReviseResponse>> Revise(string id, [Body] SubscriptionReviseRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/subscriptions/{id}/suspend")]
    Task<ApiResponse<string>> Suspend(string id, [Body] SubscriptionSuspendRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/subscriptions/{id}/cancel")]
    Task<ApiResponse<string>> Cancel(string id, [Body] SubscriptionCancelRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/subscriptions/{id}/activate")]
    Task<ApiResponse<string>> Activate(string id, [Body] SubscriptionActivateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/subscriptions/{id}/capture")]
    Task<ApiResponse<Transaction>> Capture(string id, [Body] SubscriptionCaptureRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/billing/subscriptions/{id}/transactions")]
    Task<ApiResponse<TransactionsList>> ListTransactions(string id, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
