using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalAuthorizationsApi
{
    [Get("/v2/payments/authorizations/{authorizationId}")]
    Task<ApiResponse<Authorization>> Get(string authorizationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments/authorizations/{authorizationId}/capture")]
    Task<ApiResponse<Capture>> Capture(string authorizationId, [Body] CaptureRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments/authorizations/{authorizationId}/reauthorize")]
    Task<ApiResponse<Authorization>> Reauthorize(string authorizationId, [Body] ReauthorizeRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments/authorizations/{authorizationId}/void")]
    Task<ApiResponse<Authorization>> Void(string authorizationId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
