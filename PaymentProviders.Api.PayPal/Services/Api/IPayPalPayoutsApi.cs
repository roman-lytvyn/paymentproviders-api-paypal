using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalPayoutsApi
{
    [Post("/v1/payments/payouts")]
    Task<ApiResponse<Payout>> Create([Body] CreatePayoutRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/payments/payouts/{id}")]
    Task<ApiResponse<PayoutBatch>> Get(string id, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/payments/payouts-item/{payoutItemId}")]
    Task<ApiResponse<PayoutItem>> GetItem(string payoutItemId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/payments/payouts-item/{payoutItemId}/cancel")]
    Task<ApiResponse<PayoutItem>> CancelItem(string payoutItemId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
