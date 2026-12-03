using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalProductsApi
{
    [Get("/v1/catalogs/products")]
    Task<ApiResponse<ProductCollection>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/catalogs/products")]
    Task<ApiResponse<Product>> Create([Body] ProductCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/catalogs/products/{productId}")]
    Task<ApiResponse<Product>> Get(string productId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v1/catalogs/products/{productId}")]
    Task<ApiResponse<string>> Patch(string productId, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
