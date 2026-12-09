using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Subscription plans in the sandbox.</summary>
public class PlansTests : TestsBase
{
	[Test]
	public async Task APlanCanBeCreatedChangedAndSwitchedOffAndOn()
	{
		var id = await CreatePlanAsync();

		Ok(await Client.Plans.PatchAsync(id, new List<Patch> { new() { Op = PatchOp.Replace, Path = "/name", Value = "Changed plan" } }));
		Ok(await Client.Plans.UpdatePricingSchemesAsync(id, new UpdatePricingSchemesListRequest
		{
			PricingSchemes = new List<UpdatePricingSchemeRequest>
			{
				new() { BillingCycleSequence = 1, PricingScheme = new SubscriptionPricingScheme { FixedPrice = Usd("6.00") } }
			}
		}));
		Ok(await Client.Plans.DeactivateAsync(id));
		Ok(await Client.Plans.ActivateAsync(id));

		Assert.That(Ok(await Client.Plans.GetAsync(id)).Value!.Name, Is.EqualTo("Changed plan"));
		Ok(await Client.Plans.ListAsync());
	}

	/// <summary>An active monthly plan of a new product.</summary>
	internal static async Task<string> CreatePlanAsync()
	{
		var product = Ok(await Client.Products.CreateAsync(new ProductCreateRequest { Name = "Integration test product", Type = ProductType.Service })).Value!;

		return Ok(await Client.Plans.CreateAsync(new PlanCreateRequest
		{
			ProductId = product.Id,
			Name = "Integration test plan",
			BillingCycles = new List<SubscriptionBillingCycle>
			{
				new()
				{
					TenureType = TenureType.Regular,
					Sequence = 1,
					TotalCycles = 0,
					Frequency = new Frequency { IntervalUnit = FrequencyIntervalUnit.Month, IntervalCount = 1 },
					PricingScheme = new SubscriptionPricingScheme { FixedPrice = Usd("5.00") }
				}
			},
			PaymentPreferences = new PaymentPreferences { AutoBillOutstanding = true }
		})).Value!.Id!;
	}
}
