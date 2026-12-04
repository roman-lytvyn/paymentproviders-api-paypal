namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Disputes in the sandbox.</summary>
public class DisputesTests : TestsBase
{
	[Test]
	public async Task DisputesCanBeListed()
	{
		var disputes = await Client.Disputes.ListAsync();

		Assert.That(disputes.IsSuccess, Is.True, Describe(disputes));
	}
}
