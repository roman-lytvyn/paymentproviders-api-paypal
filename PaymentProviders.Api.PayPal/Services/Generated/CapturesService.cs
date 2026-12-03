using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Captured payments of the PayPal Payments API.</summary>
public sealed partial class CapturesService
{
    private readonly PayPalTransport _transport;

    internal CapturesService(PayPalTransport transport) => _transport = transport;

    /// <summary>Show captured payment details. Shows details for a captured payment, by ID.</summary>
    public Task<PayPalResponse<Capture>> GetAsync(string captureId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapturesApi.Get(captureId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Refund captured payment. Refunds a captured payment, by ID. For a full refund, include an empty payload in the JSON request body. For a partial refund, include an <c>amount</c> object in the JSON request body.</summary>
    public Task<PayPalResponse<Refund>> RefundAsync(string captureId, RefundRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CapturesApi.Refund(captureId, request, _transport.Headers(requestOptions), cancellationToken));
}
