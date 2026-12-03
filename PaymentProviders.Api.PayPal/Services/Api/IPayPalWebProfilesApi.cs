using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalWebProfilesApi
{
    [Get("/v1/payment-experience/web-profiles")]
    Task<ApiResponse<List<WebProfile>>> List([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/payment-experience/web-profiles")]
    Task<ApiResponse<WebProfile>> Create([Body] WebProfile? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/payment-experience/web-profiles/{id}")]
    Task<ApiResponse<WebProfile>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/payment-experience/web-profiles/{id}")]
    Task<ApiResponse<string>> Update(string id, [Body] WebProfile? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v1/payment-experience/web-profiles/{id}")]
    Task<ApiResponse<string>> Patch(string id, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v1/payment-experience/web-profiles/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
