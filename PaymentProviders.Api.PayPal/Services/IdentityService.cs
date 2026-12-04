using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Identity API.</summary>
public sealed partial class IdentityService
{
    private readonly PayPalTransport _transport;

    internal IdentityService(PayPalTransport transport) => _transport = transport;

    /// <summary>Show user profile details. Shows OpenID Connect user profile information for standard claims. The attributes that are returned depend on the scopes associated with the client ID.</summary>
    public Task<PayPalResponse<Userinfo>> GetUserInfoAsync(PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.IdentityApi.GetUserInfo(_transport.Headers(requestOptions), cancellationToken));
}
