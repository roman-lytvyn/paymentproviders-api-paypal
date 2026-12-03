using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>
/// Calls the sandbox: reading operations of the main resources, and an order, a product and a draft invoice that are
/// created for the test.
/// </summary>
public class SandboxTests : TestsBase
{
	[Test]
	public async Task AnOrderCanBeCreatedAndRead()
	{
		var created = await Client.Orders.CreateAsync(new OrderRequest
		{
			Intent = "CAPTURE",
			PurchaseUnits = new List<PurchaseUnitRequest>
			{
				new() { Amount = new AmountWithBreakdown { CurrencyCode = "USD", Value = "10.00" } }
			}
		}, new PayPalRequestOptions { RequestId = Guid.NewGuid().ToString(), Prefer = "return=representation" });

		Assert.That(created.IsSuccess, Is.True, Describe(created));
		var read = await Client.Orders.GetAsync(created.Value!.Id!);
		Assert.That(read.IsSuccess, Is.True, Describe(read));
		Assert.That(read.Value!.Id, Is.EqualTo(created.Value.Id));
		Assert.That(read.Value.PurchaseUnits![0].Amount!.Value, Is.EqualTo("10.00"));
	}

	[Test]
	public async Task AMissingOrderIsAnError()
	{
		var result = await Client.Orders.GetAsync("MISSING-ORDER");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), Describe(result));
		Assert.That(result.Error!.Name, Is.Not.Null);
		Assert.That(result.DebugId, Is.Not.Null);
	}

	[Test]
	public async Task WrongCredentialsAreAnError()
	{
		var result = await PayPalClient.Create("wrong", "wrong").Orders.GetAsync("MISSING-ORDER");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), Describe(result));
		Assert.That(result.Error!.Name, Is.EqualTo("invalid_client"));
	}

	[Test]
	public async Task ProductsAndPlansCanBeListed()
	{
		var created = await Client.Products.CreateAsync(new ProductCreateRequest { Name = "Integration test product", Type = "SERVICE" });
		Assert.That(created.IsSuccess, Is.True, Describe(created));

		var products = await Client.Products.ListAsync(new ProductsListOptions { PageSize = 5, TotalRequired = true });
		Assert.That(products.IsSuccess, Is.True, Describe(products));

		var plans = await Client.Plans.ListAsync();
		Assert.That(plans.IsSuccess, Is.True, Describe(plans));
	}

	[Test]
	public async Task ADraftInvoiceCanBeCreatedAndDeleted()
	{
		var number = await Client.Invoices.GenerateNextNumberAsync();
		Assert.That(number.IsSuccess, Is.True, Describe(number));

		var created = await Client.Invoices.CreateAsync(new Invoice
		{
			Detail = new InvoiceDetail { CurrencyCode = "USD", InvoiceNumber = number.Value!.InvoiceNumberValue },
			Items = new List<InvoiceItem> { new() { Name = "Test item", Quantity = "1", UnitAmount = new Money { CurrencyCode = "USD", Value = "1.00" } } }
		}, new PayPalRequestOptions { Prefer = "return=representation" });
		Assert.That(created.IsSuccess, Is.True, Describe(created));
		var id = created.Value!.Id!;

		try
		{
			var invoices = await Client.Invoices.ListAsync();
			Assert.That(invoices.IsSuccess, Is.True, Describe(invoices));
		}
		finally
		{
			var deleted = await Client.Invoices.DeleteAsync(id);
			Assert.That(deleted.IsSuccess, Is.True, Describe(deleted));
		}
	}

	[Test]
	public async Task DisputesWebhooksAndBalancesCanBeRead()
	{
		var disputes = await Client.Disputes.ListAsync();
		var webhooks = await Client.Webhooks.ListAsync();
		var eventTypes = await Client.Webhooks.ListAvailableEventTypesAsync();

		Assert.That(disputes.IsSuccess, Is.True, Describe(disputes));
		Assert.That(webhooks.IsSuccess, Is.True, Describe(webhooks));
		Assert.That(eventTypes.IsSuccess, Is.True, Describe(eventTypes));
		Assert.That(eventTypes.Value!.EventTypes, Is.Not.Empty);
	}
}
