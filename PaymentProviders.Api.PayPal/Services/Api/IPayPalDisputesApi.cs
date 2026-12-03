using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalDisputesApi
{
    [Get("/v1/customer/disputes")]
    Task<ApiResponse<DisputeSearch>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/customer/disputes/{id}")]
    Task<ApiResponse<Dispute>> Get(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v1/customer/disputes/{id}")]
    Task<ApiResponse<SubsequentAction>> Patch(string id, [Body] List<Patch>? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/customer/disputes/{id}/adjudicate")]
    Task<ApiResponse<SubsequentAction>> Adjudicate(string id, [Body] Adjudicate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/customer/disputes/{id}/require-evidence")]
    Task<ApiResponse<SubsequentAction>> RequireEvidence(string id, [Body] RequireEvidence request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/customer/disputes/{id}/escalate")]
    Task<ApiResponse<EscalateResponse>> Escalate(string id, [Body] Escalate? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/customer/disputes/{id}/make-offer")]
    Task<ApiResponse<SubsequentAction>> MakeOffer(string id, [Body] MakeOffer? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/customer/disputes/{id}/accept-offer")]
    Task<ApiResponse<SubsequentAction>> AcceptOffer(string id, [Body] AcceptOffer? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/customer/disputes/{id}/deny-offer")]
    Task<ApiResponse<SubsequentAction>> DenyOffer(string id, [Body] DenyOffer? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
