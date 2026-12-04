using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Subscriptions of the PayPal Subscriptions API.</summary>
public sealed partial class SubscriptionsService
{
    private readonly PayPalTransport _transport;

    internal SubscriptionsService(PayPalTransport transport) => _transport = transport;

    /// <summary>List subscriptions. List all subscriptions for merchant account.</summary>
    public Task<PayPalResponse<SubscriptionCollection>> ListAsync(SubscriptionsListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create subscription. Creates a subscription.</summary>
    public Task<PayPalResponse<Subscription>> CreateAsync(SubscriptionRequestPost? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show subscription details. Shows details for a subscription, by ID.</summary>
    public Task<PayPalResponse<Subscription>> GetAsync(string id, SubscriptionsGetOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Get(id, PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update subscription. Updates a subscription which could be in <c>ACTIVE</c> or <c>SUSPENDED</c> status. You can override plan level default attributes by providing customised values for plan path in the patch request. You cannot update attributes that have already completed (Example - trial cycles can’t be updated if completed). Once overridden, changes to plan resource will not impact subscription. Any price update will not impact billing cycles within next 10 days (Applicable only for subscriptions funded by PayPal account). Following are the fields eligible for patch. Attribute or object Operations <c>billing_info.outstanding_balance</c> replace <c>custom_id</c> add,replace <c>plan.billing_cycles[@sequence==n]. pricing_scheme.fixed_price</c> add,replace <c>plan.billing_cycles[@sequence==n]. pricing_scheme.tiers</c> replace <c>plan.billing_cycles[@sequence==n]. total_cycles</c> replace <c>plan.payment_preferences. auto_bill_outstanding</c> replace <c>plan.payment_preferences. payment_failure_threshold</c> replace <c>plan.taxes.inclusive</c> add,replace <c>plan.taxes.percentage</c> add,replace <c>shipping_amount</c> add,replace <c>start_time</c> replace <c>subscriber.shipping_address</c> add,replace <c>subscriber.payment_source (for subscriptions funded by card payments)</c> replace</summary>
    public Task<PayPalResponse> PatchAsync(string id, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SubscriptionsApi.Patch(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Revise plan or quantity of subscription. Updates the quantity of the product or service in a subscription. You can also use this method to switch the plan and update the <c>shipping_amount</c>, <c>shipping_address</c> values for the subscription. This type of update requires the buyer's consent.</summary>
    public Task<PayPalResponse<SubscriptionReviseResponse>> ReviseAsync(string id, SubscriptionReviseRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Revise(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Suspend subscription. Suspends the subscription.</summary>
    public Task<PayPalResponse> SuspendAsync(string id, SubscriptionSuspendRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SubscriptionsApi.Suspend(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel subscription. Cancels the subscription.</summary>
    public Task<PayPalResponse> CancelAsync(string id, SubscriptionCancelRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SubscriptionsApi.Cancel(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Activate subscription. Activates the subscription.</summary>
    public Task<PayPalResponse> ActivateAsync(string id, SubscriptionActivateRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.SubscriptionsApi.Activate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Capture authorized payment on subscription. Captures an authorized payment from the subscriber on the subscription.</summary>
    public Task<PayPalResponse<Transaction>> CaptureAsync(string id, SubscriptionCaptureRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.Capture(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List transactions for subscription. Lists transactions for a subscription.</summary>
    public Task<PayPalResponse<TransactionsList>> ListTransactionsAsync(string id, string startTime, string endTime, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SubscriptionsApi.ListTransactions(id, PayPalQuery.From(null).Add("start_time", startTime).Add("end_time", endTime).Values, _transport.Headers(requestOptions), cancellationToken));
}
