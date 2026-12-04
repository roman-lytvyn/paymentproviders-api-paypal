namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Subscription plans in the sandbox.</summary>
public class PlansTests : TestsBase
{
	[Test]
	public async Task PlansCanBeListed()
	{
		var plans = await Client.Plans.ListAsync();

		Assert.That(plans.IsSuccess, Is.True, Describe(plans));
	}
}
