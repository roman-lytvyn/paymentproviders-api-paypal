namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Webhooks in the sandbox.</summary>
public class WebhooksTests : TestsBase
{
	[Test]
	public async Task WebhooksCanBeListed()
	{
		var webhooks = await Client.Webhooks.ListAsync();

		Assert.That(webhooks.IsSuccess, Is.True, Describe(webhooks));
	}

	[Test]
	public async Task EventTypesCanBeListed()
	{
		var eventTypes = await Client.Webhooks.ListAvailableEventTypesAsync();

		Assert.That(eventTypes.IsSuccess, Is.True, Describe(eventTypes));
		Assert.That(eventTypes.Value!.EventTypes, Is.Not.Empty);
	}
}
