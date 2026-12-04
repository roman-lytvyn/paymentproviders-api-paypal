using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalRecurringInvoicesApi
{
    [Post("/v2/invoicing/recurring-invoices")]
    Task<ApiResponse<RecurringSeries>> Create([Body] RecurringSeries request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/recurring-invoices/{id}")]
    Task<ApiResponse<RecurringSeries>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/invoicing/recurring-invoices/{id}")]
    Task<ApiResponse<RecurringSeries>> Update(string id, [Body] RecurringSeries request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoicing/recurring-invoices/{id}")]
    Task<ApiResponse<string>> Delete(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/recurring-invoices/{id}/activate")]
    Task<ApiResponse<string>> Activate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/recurring-invoices/{id}/cancel")]
    Task<ApiResponse<string>> Cancel(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/recurring-invoices/{id}/conditional-rules")]
    Task<ApiResponse<RecurringConditionalRulesList>> ListConditionalRules(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/recurring-invoices/{id}/conditional-rules")]
    Task<ApiResponse<RecurringConditionalRulesList>> CreateConditionalRules(string id, [Body] RecurringConditionalRulesList request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/recurring-invoices/{id}/conditional-rules/{conditionalRuleId}")]
    Task<ApiResponse<RecurringConditionalRule>> GetConditionalRule(string id, string conditionalRuleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/invoicing/recurring-invoices/{id}/conditional-rules/{conditionalRuleId}")]
    Task<ApiResponse<RecurringConditionalRule>> UpdateConditionalRule(string id, string conditionalRuleId, [Body] RecurringConditionalRule request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoicing/recurring-invoices/{id}/conditional-rules/{conditionalRuleId}")]
    Task<ApiResponse<string>> DeleteConditionalRule(string id, string conditionalRuleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/search-recurring-invoices")]
    Task<ApiResponse<MultipleRecurringSeries>> Search([Body] RecurringSeriesSearchData? request, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
