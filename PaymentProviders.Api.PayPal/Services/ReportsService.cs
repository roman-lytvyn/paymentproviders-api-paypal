using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Transaction search, balances and summaries of the PayPal Transaction Search API.</summary>
public sealed partial class ReportsService
{
    private readonly PayPalTransport _transport;

    internal ReportsService(PayPalTransport transport) => _transport = transport;

    /// <summary>List transactions. Lists transactions. Specify one or more query parameters to filter the transaction that appear in the response. Notes: If you specify one or more optional query parameters, the <c>ending_balance</c> response field is empty. It takes a maximum of three hours for executed transactions to appear in the list transactions call. This call lists transaction for the previous three years.</summary>
    public Task<PayPalResponse<SearchResponse>> SearchTransactionsAsync(string startDate, string endDate, ReportsSearchTransactionsOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.SearchTransactions(PayPalQuery.From(options?.ToQuery()).Add("start_date", startDate).Add("end_date", endDate).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List all balances. List all balances. Specify date time to list balances for that time that appear in the response. Notes: It takes a maximum of three hours for balances to appear in the list balances call. This call lists balances upto the previous three years.</summary>
    public Task<PayPalResponse<BalancesResponse>> GetBalancesAsync(ReportsGetBalancesOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.GetBalances(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List all balance and net activity summary. List all balance and net activity summary for each currency within a given date range.</summary>
    public Task<PayPalResponse<BalanceNetSummary>> GetBalanceNetSummaryAsync(string fromDate, string toDate, string locale, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.GetBalanceNetSummary(PayPalQuery.From(null).Add("from_date", fromDate).Add("to_date", toDate).Add("locale", locale).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List all daily summary. List all daily summary for each currency within a given date range.</summary>
    public Task<PayPalResponse<DailySummary>> GetDailySummaryAsync(string fromDate, string toDate, string locale, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.GetDailySummary(PayPalQuery.From(null).Add("from_date", fromDate).Add("to_date", toDate).Add("locale", locale).Values, _transport.Headers(requestOptions), cancellationToken));
}
