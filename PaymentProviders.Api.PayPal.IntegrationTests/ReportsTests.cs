using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Reports in the sandbox.</summary>
public class ReportsTests : TestsBase
{
	[Test]
	public async Task TransactionsAndBalancesCanBeRead()
	{
		Ok(await Client.Reports.SearchTransactionsAsync(Time(DateTime.UtcNow.AddDays(-30)), Time(DateTime.UtcNow)));
		Ok(await Client.Reports.GetBalancesAsync());
	}

	[Test]
	public async Task SummariesAreNotServedByTheSandbox()
	{
		var from = DateTime.UtcNow.AddDays(-30).ToString("yyyy-MM-dd");
		var to = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");

		Refused(await Client.Reports.GetBalanceNetSummaryAsync(from, to, "en_US"), HttpStatusCode.NotFound);
		Refused(await Client.Reports.GetDailySummaryAsync(from, to, "en_US"), HttpStatusCode.NotFound);
	}
}
