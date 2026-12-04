using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalPaymentTokensApi
{
    [Get("/v3/vault/payment-tokens")]
    Task<ApiResponse<CustomerVaultPaymentTokensResponse>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v3/vault/payment-tokens")]
    Task<ApiResponse<PaymentTokenResponse>> Create([Body] PaymentTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3/vault/payment-tokens/{id}")]
    Task<ApiResponse<PaymentTokenResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v3/vault/payment-tokens/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
