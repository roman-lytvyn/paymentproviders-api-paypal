using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Disputes. Only a buyer can open one, so the actions are tried on a dispute that does not exist.</summary>
public class DisputesTests : TestsBase
{
	private const string Missing = "PP-D-00000000";

	[Test]
	public async Task DisputesCanBeListed()
	{
		Ok(await Client.Disputes.ListAsync());
	}

	[Test]
	public async Task ActionsOnAnUnknownDisputeAreRefused()
	{
		var evidence = new DisputeEvidenceRequest { Evidences = new List<Evidence> { new() { EvidenceType = EvidenceType.ProofOfFulfillment, Notes = "Sent" } } };

		NotFound(await Client.Disputes.GetAsync(Missing));
		NotFound(await Client.Disputes.ProvideEvidenceAsync(Missing, evidence, Files()));
		NotFound(await Client.Disputes.AppealAsync(Missing, evidence, Files()));
		NotFound(await Client.Disputes.AcceptClaimAsync(Missing, new AcceptClaimRequest { Note = "Accepted" }));
		NotFound(await Client.Disputes.SendMessageAsync(Missing, new SendMessageRequest { Message = "Hello" }, Files()));
		NotFound(await Client.Disputes.AcknowledgeReturnItemAsync(Missing, new AcknowledgeReturnItemRequest { Note = "Received" }));
		NotFound(await Client.Disputes.ProvideSupportingInfoAsync(Missing, new SupportingInfoRequest { Notes = "More" }));
		NotFound(await Client.Disputes.AdjudicateAsync(Missing, new Adjudicate { AdjudicationOutcome = AdjudicationOutcome.BuyerFavor }));
		NotFound(await Client.Disputes.RequireEvidenceAsync(Missing, new RequireEvidence { Action = RequireEvidenceAction.BuyerEvidence }));
		NotFound(await Client.Disputes.MakeOfferAsync(Missing, new MakeOffer { Note = "Offer", OfferType = OfferType.Refund, OfferAmount = Usd("1.00") }));
		Refused(await Client.Disputes.PatchAsync(Missing, new List<Patch> { new() { Op = PatchOp.Add, Path = "/communication_details", Value = "x" } }),
			HttpStatusCode.BadRequest, issue: "OPERATION_NOT_SUPPORTED");
		Refused(await Client.Disputes.EscalateAsync(Missing, new Escalate { Note = "Escalate" }),
			HttpStatusCode.UnprocessableEntity, issue: "ACTION_NOT_ALLOWED_IN_CURRENT_DISPUTE_STATE");
		Refused(await Client.Disputes.AcceptOfferAsync(Missing, new AcceptOffer { Note = "Accept" }), HttpStatusCode.Forbidden, "NOT_AUTHORIZED");
		Refused(await Client.Disputes.DenyOfferAsync(Missing, new DenyOffer { Note = "Deny" }), HttpStatusCode.Forbidden, "NOT_AUTHORIZED");
	}

	private static PayPalFile[] Files() => new[] { new PayPalFile(new MemoryStream(new byte[] { 0x89, 0x50, 0x4E, 0x47 }), "proof.png", "image/png") };

	private static void NotFound(PayPalResponse response) => Refused(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
}
