using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Add Tracking API.</summary>
public sealed partial class TrackersService
{
    private readonly PayPalTransport _transport;

    internal TrackersService(PayPalTransport transport) => _transport = transport;

    /// <summary>Add tracking information for multiple PayPal transactions. Deprecation notice: Adding tracking details for an order through <c>/v1/shipping/trackers-batch</c> is deprecated as its a legacy way of integration. Use the new Orders v2 API to share tracking details with PayPal. Adds tracking information, with or without tracking numbers, for multiple PayPal transactions. Accepts up to 20 tracking IDs. For more information, see Add tracking information with tracking numbers and Add tracking information without tracking numbers.</summary>
    public Task<PayPalResponse<BatchTrackerCollection>> CreateBatchAsync(TrackerCollection? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TrackersApi.CreateBatch(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List tracking information. Lists tracking information that meet search criteria. The tracking ID is required but the tracking number is optional.</summary>
    public Task<PayPalResponse<TrackingTracker>> ListAsync(string transactionId, TrackersListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TrackersApi.List(PayPalQuery.From(options?.ToQuery()).Add("transaction_id", transactionId).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add tracking information for PayPal transaction. Adds tracking information for a PayPal transaction.</summary>
    public Task<PayPalResponse<TrackerIdentifierCollection>> CreateAsync(TrackerCollection? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TrackersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show tracking information. Shows tracking information, by tracker ID, for a PayPal transaction.</summary>
    public Task<PayPalResponse<TrackingTracker>> GetAsync(string id, TrackersGetOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TrackersApi.Get(id, PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update or cancel tracking information for PayPal transaction. Updates or cancels the tracking information for a PayPal transaction, by ID. To cancel tracking information, call this method and set the status to CANCELLED. A maximum of 5 updates are allowed for each tracking information. For more information, see Update or cancel tracking information.</summary>
    public Task<PayPalResponse> UpdateAsync(string id, TrackingTracker? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.TrackersApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));
}
