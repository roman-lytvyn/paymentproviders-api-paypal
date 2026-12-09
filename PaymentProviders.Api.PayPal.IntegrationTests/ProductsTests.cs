using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Catalog products in the sandbox.</summary>
public class ProductsTests : TestsBase
{
	[Test]
	public async Task AProductCanBeCreatedChangedReadAndListed()
	{
		var id = Ok(await Client.Products.CreateAsync(new ProductCreateRequest { Name = "Integration test product", Type = ProductType.Service })).Value!.Id!;

		Ok(await Client.Products.PatchAsync(id, new List<Patch> { new() { Op = PatchOp.Add, Path = "/description", Value = "Changed" } }));

		Assert.That(Ok(await Client.Products.GetAsync(id)).Value!.Description, Is.EqualTo("Changed"));
		Ok(await Client.Products.ListAsync(new ProductsListOptions { PageSize = 5, TotalRequired = true }));
	}
}
