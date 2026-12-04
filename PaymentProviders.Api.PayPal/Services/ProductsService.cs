using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Catalog Products API.</summary>
public sealed partial class ProductsService
{
    private readonly PayPalTransport _transport;

    internal ProductsService(PayPalTransport transport) => _transport = transport;

    /// <summary>List products. Lists products.</summary>
    public Task<PayPalResponse<ProductCollection>> ListAsync(ProductsListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create product. Creates a product.</summary>
    public Task<PayPalResponse<Product>> CreateAsync(ProductCreateRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show product details. Shows details for a product, by ID.</summary>
    public Task<PayPalResponse<Product>> GetAsync(string productId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ProductsApi.Get(productId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update product. Updates a product, by ID. You can patch these attributes and objects: Attribute or object Operations <c>description</c> add, replace, remove <c>category</c> add, replace, remove <c>image_url</c> add, replace, remove <c>home_url</c> add, replace, remove</summary>
    public Task<PayPalResponse> PatchAsync(string productId, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.ProductsApi.Patch(productId, request, _transport.Headers(requestOptions), cancellationToken));
}
