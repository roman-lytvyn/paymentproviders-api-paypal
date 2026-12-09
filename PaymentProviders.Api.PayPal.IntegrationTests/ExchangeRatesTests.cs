using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Exchange rate quotes take a contract with PayPal.</summary>
public class ExchangeRatesTests : TestsBase
{
	[Test]
	public async Task AQuoteIsRefusedWithoutAContract()
	{
		Refused(await Client.ExchangeRates.QuoteAsync(new QuoteExchangeRatesRequest
		{
			QuoteItems = new List<QuoteItem> { new() { BaseCurrency = PayPalCurrencies.Usd, BaseAmount = "10.00", QuoteCurrency = PayPalCurrencies.Eur } }
		}), HttpStatusCode.UnprocessableEntity, issue: "CONTRACT_NOT_FOUND");
	}
}
