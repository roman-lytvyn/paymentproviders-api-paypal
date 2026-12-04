using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Invoice templates of the PayPal Invoicing API.</summary>
public sealed partial class InvoiceTemplatesService
{
    private readonly PayPalTransport _transport;

    internal InvoiceTemplatesService(PayPalTransport transport) => _transport = transport;

    /// <summary>List templates. Lists merchant-created templates with associated details. The associated details include the emails, addresses, and phone numbers from the user's PayPal profile. The user can select which values to show in the business information section of their template.</summary>
    public Task<PayPalResponse<Templates>> ListAsync(InvoiceTemplatesListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceTemplatesApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create template. Creates an invoice template. You can use details from this template to create an invoice. You can create up to 50 templates. Note: Every merchant starts with three PayPal system templates that are optimized for the unit type billed. The template includes <c>Quantity</c>, <c>Hours</c>, and <c>Amount</c>.</summary>
    public Task<PayPalResponse<Template>> CreateAsync(Template request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceTemplatesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show template details. Shows details for a template, by ID.</summary>
    public Task<PayPalResponse<Template>> GetAsync(string templateId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceTemplatesApi.Get(templateId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fully update template. Fully updates a template, by ID. In the JSON request body, include a complete <c>template</c> object. This call does not support partial updates.</summary>
    public Task<PayPalResponse<Template>> UpdateAsync(string templateId, Template request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoiceTemplatesApi.Update(templateId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete template. Deletes a template, by ID.</summary>
    public Task<PayPalResponse> DeleteAsync(string templateId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoiceTemplatesApi.Delete(templateId, _transport.Headers(requestOptions), cancellationToken));
}
