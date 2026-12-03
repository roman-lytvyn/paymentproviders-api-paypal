using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalIdentityApi
{
    [Get("/v1/identity/openidconnect/userinfo")]
    Task<ApiResponse<Userinfo>> GetUserInfo([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
