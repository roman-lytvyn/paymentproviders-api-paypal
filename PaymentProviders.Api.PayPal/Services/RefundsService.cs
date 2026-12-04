using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Refunds of the PayPal Payments API.</summary>
public sealed partial class RefundsService
{
    private readonly PayPalTransport _transport;

    internal RefundsService(PayPalTransport transport) => _transport = transport;

    /// <summary>Show refund details. Shows details for a refund, by ID.</summary>
    public Task<PayPalResponse<Refund>> GetAsync(string refundId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(refundId, _transport.Headers(requestOptions), cancellationToken));
}
