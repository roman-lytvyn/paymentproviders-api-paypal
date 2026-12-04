using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Payment Links and Buttons API.</summary>
public sealed partial class PaymentLinksService
{
    private readonly PayPalTransport _transport;

    internal PaymentLinksService(PayPalTransport transport) => _transport = transport;

    /// <summary>List payment resources. Returns a paginated list of payment resources created by the authenticated merchant. Supports filtering by status and pagination parameters.</summary>
    public Task<PayPalResponse<ListPaymentResourceResponse>> ListAsync(PaymentLinksListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a payment resource for a single-item purchase. Creates a new PayPal payment resource for a single-item Buy Now checkout. Returns the full resource details including ID, payment link url, and status.</summary>
    public Task<PayPalResponse<PaymentResourceDetailedResponse>> CreateAsync(PaymentResourceEntity request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a payment resource. Retrieves details for a specific payment resource, including current status, integration configuration, and related HATEOAS links.</summary>
    public Task<PayPalResponse<PaymentResourceDetailedResponse>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentLinksApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Replace a payment resource. Replaces all editable fields of an existing payment resource. Use this for full updates.</summary>
    public Task<PayPalResponse> UpdateAsync(string id, PaymentResourceDetailedResponse request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PaymentLinksApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a payment resource. Permanently deletes the specified payment resource. Operation is irreversible and returns HTTP 204 No Content.</summary>
    public Task<PayPalResponse> DeleteAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PaymentLinksApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
