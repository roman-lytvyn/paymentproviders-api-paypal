using System.Net;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Webhook events. The sandbox keeps none until real payments happen.</summary>
public class WebhookEventsTests : TestsBase
{
	[Test]
	public async Task EventsCanBeListedAndAnUnknownOneIsRefused()
	{
		Ok(await Client.WebhookEvents.ListAsync());
		Refused(await Client.WebhookEvents.GetAsync("WH-MISSING"), HttpStatusCode.NotFound);
		Refused(await Client.WebhookEvents.ResendAsync("WH-MISSING"), HttpStatusCode.NotFound);
	}
}
