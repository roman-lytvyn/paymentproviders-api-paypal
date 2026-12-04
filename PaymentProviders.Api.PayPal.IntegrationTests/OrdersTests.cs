using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Orders in the sandbox.</summary>
public class OrdersTests : TestsBase
{
	[Test]
	public async Task AnOrderCanBeCreatedAndRead()
	{
		var created = await Client.Orders.CreateAsync(new OrderRequest
		{
			Intent = CheckoutPaymentIntent.Capture,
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
	public async Task AMinimalOrderGivesTheBuyerAnApprovalLink()
	{
		var order = await Client.Orders.CreateAsync(new OrderRequest
		{
			Intent = CheckoutPaymentIntent.Capture,
			PurchaseUnits = new List<PurchaseUnitRequest>
			{
				new() { Amount = new AmountWithBreakdown { CurrencyCode = "EUR", Value = "12.50" } }
			}
		});

		Assert.That(order.IsSuccess, Is.True, Describe(order));
		Assert.That(order.Value!.Status, Is.EqualTo(OrderStatus.Created));
		Assert.That(order.Value.Links!.Select(link => link.Rel), Does.Contain("approve"));
	}

	[Test]
	public async Task AnOrderWithReturnAddressesGivesThePayerActionLink()
	{
		var order = await Client.Orders.CreateAsync(new OrderRequest
		{
			Intent = CheckoutPaymentIntent.Capture,
			PurchaseUnits = new List<PurchaseUnitRequest>
			{
				new() { Amount = new AmountWithBreakdown { CurrencyCode = "EUR", Value = "12.50" } }
			},
			PaymentSource = new PaymentSource
			{
				Paypal = new PaypalWallet
				{
					ExperienceContext = new PaypalWalletExperienceContext
					{
						ReturnUrl = "https://example.com/thank-you",
						CancelUrl = "https://example.com/cart"
					}
				}
			}
		}, new PayPalRequestOptions { RequestId = Guid.NewGuid().ToString() });

		Assert.That(order.IsSuccess, Is.True, Describe(order));
		Assert.That(order.Value!.Status, Is.EqualTo(OrderStatus.PayerActionRequired));
		Assert.That(order.Value.Links!.Select(link => link.Rel), Does.Contain("payer-action"));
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
}
