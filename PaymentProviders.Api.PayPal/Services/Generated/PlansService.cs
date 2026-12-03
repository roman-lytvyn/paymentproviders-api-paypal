using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Billing plans of the PayPal Subscriptions API.</summary>
public sealed partial class PlansService
{
    private readonly PayPalTransport _transport;

    internal PlansService(PayPalTransport transport) => _transport = transport;

    /// <summary>List plans. Lists billing plans.</summary>
    public Task<PayPalResponse<PlanCollection>> ListAsync(PlansListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create plan. Creates a plan that defines pricing and billing cycle details for subscriptions.</summary>
    public Task<PayPalResponse<SubscriptionPlan>> CreateAsync(PlanCreateRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show plan details. Shows details for a plan, by ID.</summary>
    public Task<PayPalResponse<SubscriptionPlan>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PlansApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update plan. Updates a plan with the <c>CREATED</c> or <c>ACTIVE</c> status. For an <c>INACTIVE</c> plan, you can make only status updates. You can patch these attributes and objects: Attribute or object Operations <c>description</c> replace <c>payment_preferences.auto_bill_outstanding</c> replace <c>taxes.percentage</c> replace <c>payment_preferences.payment_failure_threshold</c> replace <c>payment_preferences.setup_fee</c> replace <c>payment_preferences.setup_fee_failure_action</c> replace <c>name</c> replace</summary>
    public Task<PayPalResponse> PatchAsync(string id, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PlansApi.Patch(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Activate plan. Activates a plan, by ID.</summary>
    public Task<PayPalResponse> ActivateAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PlansApi.Activate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Deactivate plan. Deactivates a plan, by ID.</summary>
    public Task<PayPalResponse> DeactivateAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PlansApi.Deactivate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update pricing. Updates pricing for a plan. For example, you can update a regular billing cycle from $5 per month to $7 per month.</summary>
    public Task<PayPalResponse> UpdatePricingSchemesAsync(string id, UpdatePricingSchemesListRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PlansApi.UpdatePricingSchemes(id, request, _transport.Headers(requestOptions), cancellationToken));
}
