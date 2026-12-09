using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>
/// Real sandbox deliveries to a webhook registered for the run. Skipped when no inbox is configured, see
/// <see cref="WebhookInbox"/>.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private const string ProductCreated = PayPalEventTypes.CatalogProductCreated;
	private const string PlanCreated = PayPalEventTypes.BillingPlanCreated;
	private const string CaptureCompleted = PayPalEventTypes.PaymentCaptureCompleted;

	/// <summary>The webhook ID PayPal signs a simulated event with when it is sent to an address rather than a webhook.</summary>
	private const string SimulatorWebhookId = "WEBHOOK_ID";

	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(10);

	private WebhookInbox? _inbox;
	private string? _webhook;

	[OneTimeSetUp]
	public async Task Register()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		var webhooks = Client.Webhooks;
		_inbox = await WebhookInbox.ConnectAsync("paypal");

		foreach (var left in Ok(await webhooks.ListAsync()).Value!.Webhooks ?? new List<Webhook>())
			if (WebhookInbox.IsAbandoned(left.Url, "paypal"))
				await webhooks.DeleteAsync(left.Id!);

		_webhook = Ok(await webhooks.CreateAsync(new Webhook
		{
			Url = _inbox.Url,
			EventTypes = new List<EventType> { new() { Name = ProductCreated }, new() { Name = PlanCreated }, new() { Name = CaptureCompleted } }
		})).Value!.Id;
	}

	[OneTimeTearDown]
	public async Task Remove()
	{
		if (_webhook != null)
			await Client.Webhooks.DeleteAsync(_webhook);
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task ProductAndPlanCreated_AreDeliveredAndSigned()
	{
		var plan = await PlansTests.CreatePlanAsync();
		var product = Ok(await Client.Plans.GetAsync(plan)).Value!.ProductId!;

		await Received(ProductCreated, product);
		await Received(PlanCreated, plan);
	}

	[Test]
	public async Task SimulatedEventForTheWebhook_IsDeliveredAndSigned()
	{
		var simulated = Ok(await Client.Webhooks.SimulateEventAsync(new SimulateEvent { WebhookId = _webhook, EventType = CaptureCompleted, ResourceVersion = "2.0" })).Value!;

		var delivery = await _inbox!.WaitForAsync(candidate => (string?)JObject.Parse(candidate.Text)["id"] == simulated.Id, Delivery, "the simulated event");

		// PayPal signs every simulated event as a mock one, also when the simulation names a webhook.
		await AssertSignedAsync(delivery, SimulatorWebhookId);
	}

	[Test]
	public async Task SimulatedEventForAnAddress_IsDeliveredAndSigned()
	{
		var simulated = Ok(await Client.Webhooks.SimulateEventAsync(new SimulateEvent { Url = _inbox!.Url, EventType = CaptureCompleted, ResourceVersion = "2.0" })).Value!;

		var delivery = await _inbox.WaitForAsync(candidate => (string?)JObject.Parse(candidate.Text)["id"] == simulated.Id, Delivery, "the simulated event");

		await AssertSignedAsync(delivery, SimulatorWebhookId);

		var parsed = JsonConvert.DeserializeObject<PayPalEvent>(delivery.Text)!;
		Assert.That(parsed.Capture?.Id, Is.EqualTo((string?)JObject.Parse(delivery.Text)["resource"]?["id"]), "The capture property was not filled from the delivery.");
		Assert.That(parsed.Other, Is.Null);
	}

	/// <summary>
	/// Waits for the event about one resource and checks its signature with the library. The sandbox queues real events
	/// for an unpredictable time, so the test is skipped when the event is not there in time.
	/// </summary>
	private async Task Received(string type, string resourceId)
	{
		WebhookDelivery delivery;
		try
		{
			delivery = await _inbox!.WaitForAsync(candidate =>
			{
				var body = JObject.Parse(candidate.Text);
				return (string?)body["event_type"] == type && (string?)body["resource"]?["id"] == resourceId;
			}, Delivery, $"{type} for {resourceId}");
		}
		catch (AssertionException late)
		{
			Assert.Ignore($"The sandbox has not sent the event yet. {late.Message}");
			return;
		}

		await AssertSignedAsync(delivery, _webhook!);
	}

	private static async Task AssertSignedAsync(WebhookDelivery delivery, string webhookId)
	{
		var verifier = new PayPalWebhookVerifier();
		var headers = PayPalWebhookHeaders.From(delivery.Header);

		Assert.That(await verifier.VerifyAsync(headers, webhookId, delivery.Body), Is.True, "The signature of a real delivery was not accepted.");
		Assert.That(await verifier.VerifyAsync(headers, webhookId, delivery.Body.Append((byte)' ').ToArray()), Is.False);
		Assert.That(await verifier.VerifyAsync(headers, "another-webhook", delivery.Body), Is.False);
	}
}
