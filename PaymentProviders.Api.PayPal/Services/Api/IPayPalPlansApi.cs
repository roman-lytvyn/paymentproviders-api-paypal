using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalPlansApi
{
    [Get("/v1/billing/plans")]
    Task<ApiResponse<PlanCollection>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/plans")]
    Task<ApiResponse<SubscriptionPlan>> Create([Body] PlanCreateRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/billing/plans/{id}")]
    Task<ApiResponse<SubscriptionPlan>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v1/billing/plans/{id}")]
    Task<ApiResponse<string>> Patch(string id, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/plans/{id}/activate")]
    Task<ApiResponse<string>> Activate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/plans/{id}/deactivate")]
    Task<ApiResponse<string>> Deactivate(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/billing/plans/{id}/update-pricing-schemes")]
    Task<ApiResponse<string>> UpdatePricingSchemes(string id, [Body] UpdatePricingSchemesListRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
