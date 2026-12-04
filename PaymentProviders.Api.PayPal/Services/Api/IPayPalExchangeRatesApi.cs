using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalExchangeRatesApi
{
    [Post("/v2/pricing/quote-exchange-rates")]
    Task<ApiResponse<QuoteExchangeRatesResponse>> Quote([Body] QuoteExchangeRatesRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
