using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Automatic reminders of the PayPal Invoicing API.</summary>
public sealed partial class InvoiceRemindersService
{
    private readonly PayPalTransport _transport;

    internal InvoiceRemindersService(PayPalTransport transport) => _transport = transport;

    /// <summary>Setup auto reminder configuration. Initializes the auto reminder configuration for a merchant account. This controller resource accepts an optional array of reminder configuration objects. A maximum of two reminder types are supported: <c>BEFORE_DUE</c> and <c>AFTER_DUE</c>. Implementation behavior: If both reminder types are provided in the request payload, both reminders are created using the supplied configuration and are set to ACTIVE state. If only one reminder type is provided, the provided reminder is created using the supplied configuration and is set to ACTIVE state. The missing reminder type is automatically created using the default configuration and is set to INACTIVE state. If the request payload is empty, both <c>BEFORE_DUE</c> and <c>AFTER_DUE</c> reminders are created using the default configuration and are set to INACTIVE state. Default configuration values: BEFORE_DUE: interval_unit = <c>DAY</c>, interval_value = 2, repetition = 1, send_to_invoicer = false AFTER_DUE: interval_unit = <c>DAY</c>, interval_value = 2, repetition = 2, send_to_invoicer = false Note: After successful execution, both reminder configurations (<c>BEFORE_DUE</c> and <c>AFTER_DUE</c>) will exist for the merchant account. If reminder configurations already exist for the merchant account, the request fails with a 422 Unprocessable Entity error.</summary>
    public Task<PayPalResponse<InvoiceReminderConfigurations>> SetupAsync(InvoiceAutoReminderConfigSetup? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceRemindersApi.Setup(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get all invoice auto reminder configuration. Retrieves all auto reminder configurations associated with the merchant account. This operation returns both BEFORE_DUE and AFTER_DUE reminder configurations, regardless of their current status (ACTIVE or INACTIVE). Each configuration includes complete details such as timing intervals, repetition counts, notification preferences, status information, creation and update timestamps, and HATEOAS links for managing the configurations.</summary>
    public Task<PayPalResponse<InvoiceReminderConfigurations>> ListAsync(InvoiceRemindersListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceRemindersApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve an invoice auto reminder configuration. Retrieves the details of a specific auto reminder configuration by providing its unique configuration ID. This operation returns comprehensive configuration information including the reminder type (BEFORE_DUE or AFTER_DUE), current status, timing interval settings, repetition count, notification preferences, metadata with creation and last update timestamps, and HATEOAS links for performing operations on the configuration.</summary>
    public Task<PayPalResponse<InvoiceReminderConfiguration>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceRemindersApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update invoice auto reminder configuration. Updates an existing auto reminder configuration by providing the configuration ID and the updated settings in the request body. This operation allows modification of reminder timing intervals, repetition counts, and notification preferences. Note that this performs a full update of the configuration, so all required fields must be included in the request.</summary>
    public Task<PayPalResponse<InvoiceReminderConfiguration>> UpdateAsync(string id, InvoiceReminderConfiguration request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceRemindersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Suspend invoice auto reminder configuration. Temporarily deactivates an active auto reminder configuration by marking it as inactive. This operation stops all scheduled reminder notifications without deleting the configuration. All configuration settings are preserved and can be reactivated at any time using the resume endpoint. This is useful for temporarily pausing reminders during holidays, business closures, or while making adjustments to reminder strategies. A configuration can only be suspended when it is currently in an active state.</summary>
    public Task<PayPalResponse> SuspendAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoiceRemindersApi.Suspend(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Resume invoice auto reminder configuration. This operation activates the auto reminder configuration. When a suspended configuration is resumed, reminder notifications will be sent for invoices that have invoice-level auto-reminders enabled and still have future scheduled reminder dates. Invoices issued during the suspension period are eligible only if their reminder schedules remain valid. This applies only to invoices with auto-reminders enabled. If reminders were explicitly canceled for an invoice, no reminder notifications will be sent.</summary>
    public Task<PayPalResponse> ResumeAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoiceRemindersApi.Resume(id, _transport.Headers(requestOptions), cancellationToken));
}
