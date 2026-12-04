using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalOrdersApi
{
    [Post("/v2/checkout/orders")]
    Task<ApiResponse<Order>> Create([Body] OrderRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/checkout/orders/{id}")]
    Task<ApiResponse<Order>> Get(string id, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/checkout/orders/{id}")]
    Task<ApiResponse<string>> Patch(string id, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/checkout/orders/{id}/confirm-payment-source")]
    Task<ApiResponse<Order>> ConfirmPaymentSource(string id, [Body] ConfirmOrderRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/checkout/orders/{id}/authorize")]
    Task<ApiResponse<OrderAuthorizeResponse>> Authorize(string id, [Body] OrderAuthorizeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/checkout/orders/{id}/capture")]
    Task<ApiResponse<Order>> Capture(string id, [Body] OrderCaptureRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/checkout/orders/{id}/track")]
    Task<ApiResponse<Order>> AddTracking(string id, [Body] OrderTrackerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/checkout/orders/{id}/trackers/{trackerId}")]
    Task<ApiResponse<string>> UpdateTracking(string id, string trackerId, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
