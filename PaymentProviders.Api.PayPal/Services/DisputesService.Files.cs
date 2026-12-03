using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>
/// Operations that accept documents. Without files the request is sent as JSON, with files as
/// <c>multipart/form-data</c>.
/// </summary>
public sealed partial class DisputesService
{
	/// <summary>Provide evidence. Provides evidence for a dispute, by ID.</summary>
	public Task<PayPalResponse<SubsequentAction>> ProvideEvidenceAsync(string id, DisputeEvidenceRequest? request = null, IEnumerable<PayPalFile>? files = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		PostAsync(id, "provide-evidence", request, files, "evidence-file", requestOptions, cancellationToken);

	/// <summary>Appeal dispute. Appeals a dispute, by ID.</summary>
	public Task<PayPalResponse<SubsequentAction>> AppealAsync(string id, DisputeEvidenceRequest? request = null, IEnumerable<PayPalFile>? files = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		PostAsync(id, "appeal", request, files, "evidence-file", requestOptions, cancellationToken);

	/// <summary>Accept claim. Accepts liability for a claim, by ID.</summary>
	public Task<PayPalResponse<SubsequentAction>> AcceptClaimAsync(string id, AcceptClaimRequest? request = null, IEnumerable<PayPalFile>? files = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		PostAsync(id, "accept-claim", request, files, "accept-claim-document", requestOptions, cancellationToken);

	/// <summary>Send message about dispute to other party. Sends a message about a dispute, by ID, to the other party in the dispute.</summary>
	public Task<PayPalResponse<SubsequentAction>> SendMessageAsync(string id, SendMessageRequest request, IEnumerable<PayPalFile>? files = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		PostAsync(id, "send-message", request, files, "message_document", requestOptions, cancellationToken);

	/// <summary>Acknowledge returned item. Acknowledges that the customer returned an item for a dispute, by ID.</summary>
	public Task<PayPalResponse<SubsequentAction>> AcknowledgeReturnItemAsync(string id, AcknowledgeReturnItemRequest? request = null, IEnumerable<PayPalFile>? files = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		PostAsync(id, "acknowledge-return-item", request, files, "acknowledgement_document", requestOptions, cancellationToken);

	/// <summary>Provide supporting information for dispute. Provides supporting information for a dispute, by ID.</summary>
	public Task<PayPalResponse<SubsequentAction>> ProvideSupportingInfoAsync(string id, SupportingInfoRequest? request = null, IEnumerable<PayPalFile>? files = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		PostAsync(id, "provide-supporting-info", request, files, "supporting document", requestOptions, cancellationToken);

	private Task<PayPalResponse<SubsequentAction>> PostAsync(string id, string action, object? request, IEnumerable<PayPalFile>? files, string partName,
		PayPalRequestOptions? requestOptions, CancellationToken cancellationToken) =>
		_transport.SendRequestAsync<SubsequentAction>(
			new HttpRequestMessage(HttpMethod.Post, $"/v1/customer/disputes/{Uri.EscapeDataString(id)}/{action}")
			{
				Content = PayPalTransport.JsonWithFiles(request, files, partName)
			},
			requestOptions,
			cancellationToken);
}
