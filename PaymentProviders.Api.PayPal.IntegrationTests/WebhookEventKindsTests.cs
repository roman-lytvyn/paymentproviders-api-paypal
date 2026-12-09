using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>
/// One real delivery for every event type PayPal offers: the webhook simulator sends each type to the test address, and
/// the delivery is checked for its signature and for being read into the typed property of its resource. Event types
/// the sandbox cannot deliver are listed with the reason in <see cref="WebhookLimits"/>. Skipped when no inbox is
/// configured, see <see cref="WebhookInbox"/>.
/// </summary>
public class WebhookEventKindsTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	/// <summary>The webhook ID PayPal signs a simulated event with.</summary>
	private const string SimulatorWebhookId = "WEBHOOK_ID";

	private WebhookInbox? _inbox;
	private string? _webhook;
	private readonly Dictionary<string, string> _simulated = new();
	private readonly Dictionary<string, string> _refused = new();

	[OneTimeSetUp]
	public async Task SendEveryEvent()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		_inbox = await WebhookInbox.ConnectAsync("paypal");

		foreach (var left in Ok(await Client.Webhooks.ListAsync()).Value!.Webhooks ?? new List<Webhook>())
			if (WebhookInbox.IsAbandoned(left.Url, "paypal"))
				await Client.Webhooks.DeleteAsync(left.Id!);

		_webhook = Ok(await Client.Webhooks.CreateAsync(new Webhook { Url = _inbox.Url, EventTypes = new List<EventType> { new() { Name = "*" } } })).Value!.Id;
		foreach (var type in WebhookEventNames.All.Where(type => !WebhookLimits.Reasons.ContainsKey(type)))
		{
			var response = await Client.Webhooks.SimulateEventAsync(new SimulateEvent { WebhookId = _webhook, EventType = type, ResourceVersion = "2.0" });
			if (response.IsSuccess)
				_simulated[type] = response.Value!.Id!;
			else
				_refused[type] = Describe(response);
		}
	}

	[OneTimeTearDown]
	public async Task Close()
	{
		if (_webhook != null)
			await Client.Webhooks.DeleteAsync(_webhook);
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[TestCaseSource(typeof(WebhookEventNames), nameof(WebhookEventNames.All))]
	public async Task EventType_IsDeliveredSignedAndTyped(string type)
	{
		if (WebhookLimits.Reasons.TryGetValue(type, out var reason))
			Assert.Ignore(reason);
		Assert.That(_refused.TryGetValue(type, out var refusal), Is.False, refusal);

		var id = _simulated[type];
		var delivery = await _inbox!.WaitForAsync(candidate => (string?)JObject.Parse(candidate.Text)["id"] == id, Delivery, type);

		var verifier = new PayPalWebhookVerifier();
		var headers = PayPalWebhookHeaders.From(delivery.Header);
		var signedAs = await verifier.VerifyAsync(headers, _webhook!, delivery.Body) ? "the webhook"
			: await verifier.VerifyAsync(headers, SimulatorWebhookId, delivery.Body) ? "the simulator" : null;
		Assert.That(signedAs, Is.Not.Null, "The signature was not accepted.");
		TestContext.Out.WriteLine($"{type}: signed for {signedAs}");

		var raw = JObject.Parse(delivery.Text);
		var parsed = JsonConvert.DeserializeObject<PayPalEvent>(delivery.Text)!;
		// The simulator answers some types with the canned event of the same family, so the type is only reported.
		Assert.That(parsed.EventType, Is.Not.Null);
		if (parsed.EventType != type)
			TestContext.Out.WriteLine($"{type}: the simulator sent {parsed.EventType}");
		Assert.That(parsed.Id, Is.EqualTo(id));
		Assert.That(raw["resource"], Is.Not.Null);
		var filled = new object?[] { parsed.Authorization, parsed.Capture, parsed.Order, parsed.Dispute, parsed.Invoice, parsed.PayoutBatch, parsed.Refund, parsed.Subscription, parsed.Other }
			.Count(property => property != null);
		Assert.That(filled, Is.EqualTo(1), "The resource was not read into exactly one property.");
		TestContext.Out.WriteLine($"{type}: resource_type={parsed.ResourceType}, other={parsed.Other != null}");
	}
}
