using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalInvoicesApi
{
    [Get("/v2/invoicing/invoices")]
    Task<ApiResponse<Invoices>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices")]
    Task<ApiResponse<Invoice>> Create([Body] Invoice request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices/{invoiceId}/send")]
    Task<ApiResponse<LinkDescription>> Send(string invoiceId, [Body] Notification? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices/{invoiceId}/remind")]
    Task<ApiResponse<string>> Remind(string invoiceId, [Body] Notification? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices/{invoiceId}/cancel")]
    Task<ApiResponse<string>> Cancel(string invoiceId, [Body] Notification request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices/{invoiceId}/payments")]
    Task<ApiResponse<PaymentReference>> RecordPayment(string invoiceId, [Body] PaymentDetail request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoicing/invoices/{invoiceId}/payments/{transactionId}")]
    Task<ApiResponse<string>> DeletePayment(string invoiceId, string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices/{invoiceId}/refunds")]
    Task<ApiResponse<RefundReference>> RecordRefund(string invoiceId, [Body] RefundDetail request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoicing/invoices/{invoiceId}/refunds/{transactionId}")]
    Task<ApiResponse<string>> DeleteRefund(string invoiceId, string transactionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/generate-next-invoice-number")]
    Task<ApiResponse<InvoiceNumber>> GenerateNextNumber([Body] Fetchtype? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/invoices/{invoiceId}")]
    Task<ApiResponse<Invoice>> Get(string invoiceId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/invoicing/invoices/{invoiceId}")]
    Task<ApiResponse<Invoice>> Update(string invoiceId, [Body] Invoice request, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoicing/invoices/{invoiceId}")]
    Task<ApiResponse<string>> Delete(string invoiceId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/search-invoices")]
    Task<ApiResponse<Invoices>> Search([Body] SearchData? request, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/invoices/{id}/conditional-rules/{conditionalRuleId}")]
    Task<ApiResponse<ConditionalRule>> GetConditionalRule(string id, string conditionalRuleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/invoicing/invoices/{id}/conditional-rules/{conditionalRuleId}")]
    Task<ApiResponse<ConditionalRule>> UpdateConditionalRule(string id, string conditionalRuleId, [Body] ConditionalRule request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoicing/invoices/{id}/conditional-rules/{conditionalRuleId}")]
    Task<ApiResponse<string>> DeleteConditionalRule(string id, string conditionalRuleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/invoices/{id}/conditional-rules")]
    Task<ApiResponse<ConditionalRules>> ListConditionalRules(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices/{id}/conditional-rules")]
    Task<ApiResponse<ConditionalRules>> CreateConditionalRules(string id, [Body] ConditionalRules? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/invoices/{id}/cancel-reminders")]
    Task<ApiResponse<string>> CancelReminders(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/accounting-sync/merchant/connections")]
    Task<ApiResponse<Connections>> ListAccountingConnections([HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/accounting-sync/invoices/{id}/connections")]
    Task<ApiResponse<InvoiceConnectionDetails>> GetAccountingConnections(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
