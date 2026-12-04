using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalPaymentMethodsApi
{
    [Post("/v2/payments/find-eligible-methods")]
    Task<ApiResponse<FindEligibleMethodsResponse>> FindEligible([Body] FindEligibleMethodsRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
