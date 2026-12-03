using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalCapturesApi
{
    [Get("/v2/payments/captures/{captureId}")]
    Task<ApiResponse<Capture>> Get(string captureId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/payments/captures/{captureId}/refund")]
    Task<ApiResponse<Refund>> Refund(string captureId, [Body] RefundRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
