using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Eligible payment methods of the PayPal Payments API.</summary>
public sealed partial class PaymentMethodsService
{
    private readonly PayPalTransport _transport;

    internal PaymentMethodsService(PayPalTransport transport) => _transport = transport;

    /// <summary>Find a list of eligible payment methods. Get a list of eligible payment methods based on the input parameters provided.</summary>
    public Task<PayPalResponse<FindEligibleMethodsResponse>> FindEligibleAsync(FindEligibleMethodsRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentMethodsApi.FindEligible(request, _transport.Headers(requestOptions), cancellationToken));
}
