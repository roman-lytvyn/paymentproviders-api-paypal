using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Setup tokens of the PayPal Payment Method Tokens API.</summary>
public sealed partial class SetupTokensService
{
    private readonly PayPalTransport _transport;

    internal SetupTokensService(PayPalTransport transport) => _transport = transport;

    /// <summary>Create a setup token. Creates a Setup Token from the given payment source and adds it to the Vault of the associated customer.</summary>
    public Task<PayPalResponse<SetupTokenResponse>> CreateAsync(SetupTokenRequest request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SetupTokensApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a setup token. Returns a readable representation of temporarily vaulted payment source associated with the setup token id.</summary>
    public Task<PayPalResponse<SetupTokenResponse>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.SetupTokensApi.Get(id, _transport.Headers(requestOptions), cancellationToken));
}
