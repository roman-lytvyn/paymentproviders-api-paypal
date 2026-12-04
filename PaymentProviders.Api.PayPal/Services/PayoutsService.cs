using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Payouts API.</summary>
public sealed partial class PayoutsService
{
    private readonly PayPalTransport _transport;

    internal PayoutsService(PayPalTransport transport) => _transport = transport;

    /// <summary>Create batch payout. Creates a batch payout. In the JSON request body, pass a <c>sender_batch_header</c> and an <c>items</c> array. The <c>sender_batch_header</c> defines how to handle the payout. The <c>items</c> array defines the payout items. You can make payouts to one or more recipients. Notes: PayPal does not process duplicate payouts. If you specify a <c>sender_batch_id</c> that was used in the last 30 days, the API rejects the request with an error message that shows the duplicate <c>sender_batch_id</c> and includes a HATEOAS link to the original payout with the same <c>sender_batch_id</c>. If you receive an HTTP <c>5nn</c> status code, you can safely retry the request with the same <c>sender_batch_id</c>. The Payouts API does not support build notation (BN) codes. In a future Payouts release, you can optionally provide BN codes in the <c>PayPal-Partner-Attribution-Id</c> request header. For information about the <c>PayPal-Partner-Attribution-Id</c> header, see HTTP request headers. To learn about or request a BN code, contact your partner manager or see PayPal Partner Program.</summary>
    public Task<PayPalResponse<Payout>> CreateAsync(CreatePayoutRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show payout batch details. Shows the latest status of a batch payout. Includes the transaction status and other data for individual payout items.</summary>
    public Task<PayPalResponse<PayoutBatch>> GetAsync(string id, PayoutsGetOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.Get(id, PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show payout item details. Shows details for a payout item, by ID. A <c>payout_item_id</c> helps you identify denied payments. If a payment is denied, you can use the <c>payout_item_id</c> to identify the payment even if it lacks a <c>transaction_id</c>.</summary>
    public Task<PayPalResponse<PayoutItem>> GetItemAsync(string payoutItemId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.GetItem(payoutItemId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel unclaimed payout item. Cancels an unclaimed payout item, by ID. If no one claims the unclaimed item within 30 days, the API automatically returns the funds to the sender. Use this call to cancel the unclaimed item before the automatic 30-day refund. You can cancel payout items with a <c>transaction_status</c> of <c>UNCLAIMED</c>.</summary>
    public Task<PayPalResponse<PayoutItem>> CancelItemAsync(string payoutItemId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PayoutsApi.CancelItem(payoutItemId, _transport.Headers(requestOptions), cancellationToken));
}
