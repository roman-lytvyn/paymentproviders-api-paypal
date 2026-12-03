using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Disputes API.</summary>
public sealed partial class DisputesService
{
    private readonly PayPalTransport _transport;

    internal DisputesService(PayPalTransport transport) => _transport = transport;

    /// <summary>List disputes. Lists disputes with a summary set of details, which shows the <c>dispute_id</c>, <c>reason</c>, <c>status</c>, <c>dispute_state</c>, <c>dispute_life_cycle_stage</c>, <c>dispute_channel</c>, <c>dispute_amount</c>, <c>create_time</c> and <c>update_time</c> fields. To filter the disputes in the response, specify one or more optional query parameters. To limit the number of disputes in the response, specify the <c>page_size</c> query parameter. To list multiple disputes, set these query parameters in the request: <c>page_size=2</c> <c>start_time</c> instead of <c>disputed_transaction_id</c> If the response contains more than two disputes, it lists two disputes and includes a HATEOAS link to the next page of results.</summary>
    public Task<PayPalResponse<DisputeSearch>> ListAsync(DisputesListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show dispute details. Shows details for a dispute, by ID. Note: The fields that appear in the response depend on the access. For example, if the merchant requests shows dispute details, the customer's email ID does not appear.</summary>
    public Task<PayPalResponse<Dispute>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Partially update dispute. Partially updates a dispute, by ID. Seller can update the <c>communication_detail</c> value or The partner can add the <c>partner action</c> information.</summary>
    public Task<PayPalResponse<SubsequentAction>> PatchAsync(string id, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Patch(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Settle dispute. Important: This method is for sandbox use only. Settles a dispute in either the customer's or merchant's favor. Merchants can make this call in the sandbox to complete end-to-end dispute resolution testing, which mimics the dispute resolution that PayPal agents normally complete. To make this call, the dispute <c>status</c> must be <c>UNDER_REVIEW</c> and <c>adjudicate</c> link should be available in the HATEOAS links of the show dispute details response.</summary>
    public Task<PayPalResponse<SubsequentAction>> AdjudicateAsync(string id, Adjudicate? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Adjudicate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update dispute status. Important: This method is for sandbox use only. Updates the status of a dispute, by ID, from <c>UNDER_REVIEW</c> to either: <c>WAITING_FOR_BUYER_RESPONSE</c> <c>WAITING_FOR_SELLER_RESPONSE</c> This status change enables either the customer or merchant to submit evidence for the dispute. To make this call, the dispute <c>status</c> must be <c>UNDER_REVIEW</c> and <c>require-evidence</c> link should be available in the HATEOAS links of the show dispute details response. Specify an <c>action</c> value in the JSON request body to indicate whether the status change enables the customer or merchant to submit evidence: If <c>action</c> is The <c>status</c> updates to <c>BUYER_EVIDENCE</c> <c>WAITING_FOR_BUYER_RESPONSE</c> <c>SELLER_EVIDENCE</c> <c>WAITING_FOR_SELLER_RESPONSE</c> .</summary>
    public Task<PayPalResponse<SubsequentAction>> RequireEvidenceAsync(string id, RequireEvidence request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.RequireEvidence(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Escalate dispute to claim. Escalates the dispute, by ID, to a PayPal claim. To make this call, the stage in the dispute lifecycle must be <c>INQUIRY</c>.</summary>
    public Task<PayPalResponse<EscalateResponse>> EscalateAsync(string id, Escalate? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Escalate(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Make offer to resolve dispute. Makes an offer to the other party to resolve a dispute, by ID. To make this call, the stage in the dispute lifecycle must be <c>INQUIRY</c>. If the customer accepts the offer, PayPal automatically makes a refund. Allowed offer_type values for the request is available in dispute details allowed response options object.</summary>
    public Task<PayPalResponse<SubsequentAction>> MakeOfferAsync(string id, MakeOffer? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.MakeOffer(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Accept offer to resolve dispute. The customer accepts the offer from merchant to resolve a dispute, by ID. PayPal automatically refunds the amount proposed by merchant to the customer.</summary>
    public Task<PayPalResponse<SubsequentAction>> AcceptOfferAsync(string id, AcceptOffer? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.AcceptOffer(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Deny offer to resolve dispute. Denies an offer that the merchant proposes for a dispute, by ID.</summary>
    public Task<PayPalResponse<SubsequentAction>> DenyOfferAsync(string id, DenyOffer? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.DenyOffer(id, request, _transport.Headers(requestOptions), cancellationToken));
}
