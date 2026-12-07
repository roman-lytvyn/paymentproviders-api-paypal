using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Payment links in the sandbox.</summary>
public class PaymentLinksTests : TestsBase
{
	[Test]
	public async Task ALinkCanBeCreatedReadChangedAndDeleted()
	{
		var created = Ok(await Client.PaymentLinks.CreateAsync(new PaymentResourceEntity
		{
			IntegrationMode = "LINK",
			Type = "BUY_NOW",
			LineItems = new List<PaymentLinkLineItem> { new() { Name = "Test item", UnitAmount = Usd("10.00") } }
		})).Value!;
		var id = created.Id!;

		try
		{
			Ok(await Client.PaymentLinks.UpdateAsync(id, new PaymentResourceDetailedResponse
			{
				IntegrationMode = "LINK",
				Type = "BUY_NOW",
				Reusable = "MULTIPLE",
				LineItems = new List<PaymentLinkLineItem> { new() { Name = "Changed item", UnitAmount = Usd("11.00") } }
			}));
			Assert.That(Ok(await Client.PaymentLinks.GetAsync(id)).Value!.LineItems![0].Name, Is.EqualTo("Changed item"));
			Ok(await Client.PaymentLinks.ListAsync());
		}
		finally
		{
			Ok(await Client.PaymentLinks.DeleteAsync(id));
		}
	}
}
