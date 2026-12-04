using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Authorized payments of the PayPal Payments API.</summary>
public sealed partial class AuthorizationsService
{
    private readonly PayPalTransport _transport;

    internal AuthorizationsService(PayPalTransport transport) => _transport = transport;

    /// <summary>Show details for authorized payment. Shows details for an authorized payment, by ID.</summary>
    public Task<PayPalResponse<Authorization>> GetAsync(string authorizationId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthorizationsApi.Get(authorizationId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Capture authorized payment. Captures an authorized payment, by ID.</summary>
    public Task<PayPalResponse<Capture>> CaptureAsync(string authorizationId, CaptureRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthorizationsApi.Capture(authorizationId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Reauthorize authorized payment. Reauthorizes an authorized PayPal account payment, by ID. To ensure that funds are still available, reauthorize a payment after its initial three-day honor period expires. Within the 29-day authorization period, you can issue multiple re-authorizations after the honor period expires. If 30 days have transpired since the date of the original authorization, you must create an authorized payment instead of reauthorizing the original authorized payment. A reauthorized payment itself has a new honor period of three days. You can reauthorize an authorized payment from 4 to 29 days after the 3-day honor period. The allowed amount depends on context and geography, for example in US it is up to 115% of the original authorized amount, not to exceed an increase of $75 USD. Supports only the <c>amount</c> request parameter.</summary>
    public Task<PayPalResponse<Authorization>> ReauthorizeAsync(string authorizationId, ReauthorizeRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthorizationsApi.Reauthorize(authorizationId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Void authorized payment. Voids, or cancels, an authorized payment, by ID. You cannot void an authorized payment that has been fully captured.</summary>
    public Task<PayPalResponse<Authorization>> VoidAsync(string authorizationId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthorizationsApi.Void(authorizationId, _transport.Headers(requestOptions), cancellationToken));
}
