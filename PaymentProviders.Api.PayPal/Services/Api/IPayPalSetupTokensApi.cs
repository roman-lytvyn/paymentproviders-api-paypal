using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalSetupTokensApi
{
    [Post("/v3/vault/setup-tokens")]
    Task<ApiResponse<SetupTokenResponse>> Create([Body] SetupTokenRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v3/vault/setup-tokens/{id}")]
    Task<ApiResponse<SetupTokenResponse>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
