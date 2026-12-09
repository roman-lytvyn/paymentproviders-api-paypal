using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Recurring invoice series in the sandbox.</summary>
public class RecurringInvoicesTests : TestsBase
{
	[Test]
	public async Task ASeriesCanBeCreatedChangedActivatedAndCancelled()
	{
		var series = Series();
		var id = await CreateAsync(series);

		Ok(await Client.RecurringInvoices.GetAsync(id));
		Ok(await Client.RecurringInvoices.UpdateAsync(id, series));
		Ok(await Client.RecurringInvoices.SearchAsync(new RecurringSeriesSearchData()));
		Ok(await Client.RecurringInvoices.ActivateAsync(id));
		Ok(await Client.RecurringInvoices.CancelAsync(id));
		Refused(await Client.RecurringInvoices.DeleteAsync(id), HttpStatusCode.UnprocessableEntity, issue: "RECURRING_INVOICES_CANNOT_BE_DELETED");
	}

	[Test]
	public async Task ADraftSeriesCanBeDeleted()
	{
		var id = await CreateAsync(Series());

		Ok(await Client.RecurringInvoices.DeleteAsync(id));
	}

	[Test]
	public async Task ConditionalRulesOfASeriesAreNotServedByTheSandbox()
	{
		var id = await CreateAsync(Series());
		var rule = new RecurringConditionalRule { ConditionalRuleType = ConditionalRuleType.AutoCancel };
		const string missing = "CR-NONE";

		Refused(await Client.RecurringInvoices.CreateConditionalRulesAsync(id,
			new RecurringConditionalRulesList { Rules = new List<RecurringConditionalRule> { rule } }), HttpStatusCode.NotFound);
		Refused(await Client.RecurringInvoices.ListConditionalRulesAsync(id), HttpStatusCode.NotFound);
		Refused(await Client.RecurringInvoices.GetConditionalRuleAsync(id, missing), HttpStatusCode.NotFound);
		Refused(await Client.RecurringInvoices.UpdateConditionalRuleAsync(id, missing, rule), HttpStatusCode.NotFound);
		Refused(await Client.RecurringInvoices.DeleteConditionalRuleAsync(id, missing), HttpStatusCode.NotFound);
	}

	private static async Task<string> CreateAsync(RecurringSeries series) =>
		Ok(await Client.RecurringInvoices.CreateAsync(series, new PayPalRequestOptions { Prefer = "return=representation" })).Value!.Id!;

	private static RecurringSeries Series() => new()
	{
		PlanDetail = new InvoicePlan
		{
			TotalCycles = 3,
			Frequency = new PlanFrequency { IntervalUnit = FrequencyIntervalUnit.Month, IntervalCount = 1 },
			StartSeriesDate = DateTime.UtcNow.AddDays(10).ToString("yyyy-MM-dd")
		},
		RecurringInfo = new RecurringInfo
		{
			Detail = new RecurringSeriesDetail { CurrencyCode = PayPalCurrencies.Usd },
			PrimaryRecipients = new List<RecipientInfo> { new() { BillingInfo = new BillingInfo { EmailAddress = "jane.doe@example.com" } } },
			Items = new List<InvoiceItem> { new() { Name = "Test item", Quantity = "1", UnitAmount = Usd("10.00") } }
		}
	};
}
