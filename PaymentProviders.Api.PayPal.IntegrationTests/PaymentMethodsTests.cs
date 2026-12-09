using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Payment method eligibility in the sandbox.</summary>
public class PaymentMethodsTests : TestsBase
{
	[Test]
	public async Task EligibleMethodsForAPurchaseCanBeFound()
	{
		Ok(await Client.PaymentMethods.FindEligibleAsync(new FindEligibleMethodsRequest
		{
			PurchaseUnits = new List<EligibilityPurchaseUnitRequest> { new() { Amount = new AmountWithBreakdown { CurrencyCode = PayPalCurrencies.Usd, Value = "10.00" } } }
		}));
	}
}
