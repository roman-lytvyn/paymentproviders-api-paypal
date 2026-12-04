using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Catalog products in the sandbox.</summary>
public class ProductsTests : TestsBase
{
	[Test]
	public async Task AProductCanBeCreatedAndListed()
	{
		var created = await Client.Products.CreateAsync(new ProductCreateRequest { Name = "Integration test product", Type = "SERVICE" });
		Assert.That(created.IsSuccess, Is.True, Describe(created));

		var products = await Client.Products.ListAsync(new ProductsListOptions { PageSize = 5, TotalRequired = true });
		Assert.That(products.IsSuccess, Is.True, Describe(products));
	}
}
