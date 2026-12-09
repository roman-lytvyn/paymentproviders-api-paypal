using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Webhooks in the sandbox.</summary>
public class WebhooksTests : TestsBase
{
	private const string EventName = PayPalEventTypes.PaymentCaptureCompleted;

	[Test]
	public async Task AWebhookCanBeCreatedChangedSimulatedAndDeleted()
	{
		var id = Ok(await Client.Webhooks.CreateAsync(new Webhook
		{
			Url = "https://example.com/" + Unique("hook"),
			EventTypes = new List<EventType> { new() { Name = EventName } }
		})).Value!.Id!;

		try
		{
			var url = "https://example.com/" + Unique("hook");
			Ok(await Client.Webhooks.UpdateAsync(id, new List<Patch> { new() { Op = PatchOp.Replace, Path = "/url", Value = url } }));
			Assert.That(Ok(await Client.Webhooks.GetAsync(id)).Value!.Url, Is.EqualTo(url));
			Ok(await Client.Webhooks.ListAsync());
			Ok(await Client.Webhooks.ListEventTypesAsync(id));
			Ok(await Client.Webhooks.SimulateEventAsync(new SimulateEvent { WebhookId = id, EventType = EventName, ResourceVersion = "2.0" }));
			await AssertASignaturePayPalDidNotMakeFailsAsync(id);
		}
		finally
		{
			Ok(await Client.Webhooks.DeleteAsync(id));
		}
	}

	[Test]
	public async Task EventTypesCanBeListed()
	{
		var eventTypes = Ok(await Client.Webhooks.ListAvailableEventTypesAsync());

		Assert.That(eventTypes.Value!.EventTypes, Is.Not.Empty);
	}

	[Test]
	public async Task AWebhookLookupCanBeCreatedReadAndDeleted()
	{
		var created = await Client.Webhooks.CreateLookupAsync();
		// The account keeps one lookup, so an existing one makes the creation fail.
		var id = created.Value?.Id ?? Ok(await Client.Webhooks.ListLookupsAsync()).Value!.WebhooksLookups?.FirstOrDefault()?.Id;
		Assert.That(id, Is.Not.Null, Describe(created));

		Ok(await Client.Webhooks.ListLookupsAsync());
		Ok(await Client.Webhooks.GetLookupAsync(id!));
		Ok(await Client.Webhooks.DeleteLookupAsync(id!));
	}

	[Test]
	public async Task AnUnknownCallbackCertificateIsRefused()
	{
		Refused(await Client.Orders.GetCallbackCertificateAsync("MISSING"), HttpStatusCode.BadRequest);
	}

	private static async Task AssertASignaturePayPalDidNotMakeFailsAsync(string webhookId)
	{
		var headers = new PayPalWebhookHeaders
		{
			TransmissionId = Guid.NewGuid().ToString(),
			TransmissionTime = Time(DateTime.UtcNow),
			TransmissionSignature = Convert.ToBase64String(new byte[256]),
			CertUrl = "https://api.sandbox.paypal.com/v1/notifications/certs/CERT-360caa42-fca2a594-1d93a270",
			AuthAlgorithm = "SHA256withRSA"
		};

		var result = Ok(await Client.Webhooks.VerifySignatureAsync(headers, webhookId, "{\"id\":\"WH-1\"}"));

		Assert.That(result.Value!.VerificationStatus, Is.EqualTo(WebhookVerificationStatus.Failure));
	}
}
