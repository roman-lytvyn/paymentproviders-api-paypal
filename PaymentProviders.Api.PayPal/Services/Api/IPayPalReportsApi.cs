using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalReportsApi
{
    [Get("/v1/reporting/transactions")]
    Task<ApiResponse<SearchResponse>> SearchTransactions([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/reporting/balances")]
    Task<ApiResponse<BalancesResponse>> GetBalances([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/reporting/get-balance-net-summary")]
    Task<ApiResponse<BalanceNetSummary>> GetBalanceNetSummary([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/reporting/get-daily-summary")]
    Task<ApiResponse<DailySummary>> GetDailySummary([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
