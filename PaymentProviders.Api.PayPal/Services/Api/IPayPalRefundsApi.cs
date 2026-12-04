using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalRefundsApi
{
    [Get("/v2/payments/refunds/{refundId}")]
    Task<ApiResponse<Refund>> Get(string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
