using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalInvoiceRemindersApi
{
    [Post("/v2/invoicing/setup-reminders")]
    Task<ApiResponse<InvoiceReminderConfigurations>> Setup([Body] InvoiceAutoReminderConfigSetup? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/reminders")]
    Task<ApiResponse<InvoiceReminderConfigurations>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/reminders/{id}")]
    Task<ApiResponse<InvoiceReminderConfiguration>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/invoicing/reminders/{id}")]
    Task<ApiResponse<InvoiceReminderConfiguration>> Update(string id, [Body] InvoiceReminderConfiguration request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/reminders/{id}/suspend")]
    Task<ApiResponse<string>> Suspend(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/reminders/{id}/resume")]
    Task<ApiResponse<string>> Resume(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
