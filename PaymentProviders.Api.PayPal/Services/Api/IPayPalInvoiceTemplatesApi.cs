using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalInvoiceTemplatesApi
{
    [Get("/v2/invoicing/templates")]
    Task<ApiResponse<Templates>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoicing/templates")]
    Task<ApiResponse<Template>> Create([Body] Template request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoicing/templates/{templateId}")]
    Task<ApiResponse<Template>> Get(string templateId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/invoicing/templates/{templateId}")]
    Task<ApiResponse<Template>> Update(string templateId, [Body] Template request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoicing/templates/{templateId}")]
    Task<ApiResponse<string>> Delete(string templateId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
