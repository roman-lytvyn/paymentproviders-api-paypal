using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Payment tokens of the PayPal Payment Method Tokens API.</summary>
public sealed partial class PaymentTokensService
{
    private readonly PayPalTransport _transport;

    internal PaymentTokensService(PayPalTransport transport) => _transport = transport;

    /// <summary>List all payment tokens. Returns all payment tokens for a customer.</summary>
    public Task<PayPalResponse<CustomerVaultPaymentTokensResponse>> ListAsync(string customerId, PaymentTokensListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentTokensApi.List(PayPalQuery.From(options?.ToQuery()).Add("customer_id", customerId).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create payment token for a given payment source. Creates a Payment Token from the given payment source and adds it to the Vault of the associated customer.</summary>
    public Task<PayPalResponse<PaymentTokenResponse>> CreateAsync(PaymentTokenRequest request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentTokensApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a payment token. Returns a readable representation of vaulted payment source associated with the payment token id.</summary>
    public Task<PayPalResponse<PaymentTokenResponse>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentTokensApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete payment token. Delete the payment token associated with the payment token id.</summary>
    public Task<PayPalResponse> DeleteAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.PaymentTokensApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
