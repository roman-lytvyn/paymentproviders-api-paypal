using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalPaymentLinksApi
{
    [Get("/v1/checkout/payment-resources")]
    Task<ApiResponse<ListPaymentResourceResponse>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/checkout/payment-resources")]
    Task<ApiResponse<PaymentResourceDetailedResponse>> Create([Body] PaymentResourceEntity request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/checkout/payment-resources/{id}")]
    Task<ApiResponse<PaymentResourceDetailedResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/checkout/payment-resources/{id}")]
    Task<ApiResponse<string>> Update(string id, [Body] PaymentResourceDetailedResponse request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v1/checkout/payment-resources/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
