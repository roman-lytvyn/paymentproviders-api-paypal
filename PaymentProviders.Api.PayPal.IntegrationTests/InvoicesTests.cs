using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Invoices in the sandbox.</summary>
public class InvoicesTests : TestsBase
{
	private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47 };

	private static readonly Notification Quietly = new() { SendToRecipient = false, SendToInvoicer = false };

	[Test]
	public async Task ADraftInvoiceCanBeChangedFoundAndDeleted()
	{
		var number = Ok(await Client.Invoices.GenerateNextNumberAsync()).Value!.InvoiceNumberValue!;
		var draft = Draft();
		draft.Detail!.InvoiceNumber = number;
		var id = await CreateAsync(draft);

		draft.Detail.Note = "Changed";
		Ok(await Client.Invoices.UpdateAsync(id, draft, new InvoicesUpdateOptions { SendToRecipient = false, SendToInvoicer = false }));

		Assert.That(Ok(await Client.Invoices.GetAsync(id)).Value!.Detail!.Note, Is.EqualTo("Changed"));
		Ok(await Client.Invoices.ListAsync());
		Ok(await Client.Invoices.SearchAsync(new SearchData { InvoiceNumber = number }));
		Ok(await Client.Invoices.DeleteAsync(id));
	}

	[Test]
	public async Task ASentInvoiceHasAQrCodeCanBeRemindedAndCancelled()
	{
		var id = await CreateAsync(Draft());
		Ok(await Client.Invoices.SendAsync(id, Quietly));

		var qrCode = Ok(await Client.Invoices.GenerateQrCodeAsync(id, new InvoiceQrCodeRequest { Width = 150, Height = 150 }));
		Assert.That(qrCode.Value!.Take(4), Is.EqualTo(PngSignature));
		Ok(await Client.Invoices.RemindAsync(id, Quietly));
		Ok(await Client.Invoices.CancelAsync(id, Quietly));
	}

	[Test]
	public async Task PaymentsAndRefundsCanBeRecordedAndRemoved()
	{
		var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
		var paid = await CreateSentAsync();
		Ok(await Client.Invoices.RecordPaymentAsync(paid, new PaymentDetail { Method = InvoicePaymentMethod.Cash, Amount = Usd("5.00"), PaymentDate = today }));
		var payment = Ok(await Client.Invoices.GetAsync(paid)).Value!.Payments!.Transactions![0].PaymentId!;

		Ok(await Client.Invoices.DeletePaymentAsync(paid, payment));

		Ok(await Client.Invoices.RecordPaymentAsync(paid, new PaymentDetail { Method = InvoicePaymentMethod.Cash, Amount = Usd("5.00"), PaymentDate = today }));
		var refund = Ok(await Client.Invoices.RecordRefundAsync(paid, new RefundDetail { Method = InvoicePaymentMethod.Cash, Amount = Usd("1.00"), RefundDate = today }));
		Ok(await Client.Invoices.DeleteRefundAsync(paid, refund.Value!.RefundId!));
	}

	[Test]
	public async Task ConditionalRulesOfAnInvoice()
	{
		var id = await CreateAsync(Draft());
		var terms = new RuleExpiryTerms { RuleExpiryCondition = ConditionalRuleCondition.ThirtyDaysAfterDueDate };
		var rule = new ConditionalRule { ConditionalRuleType = ConditionalRuleType.AutoCancel, RuleExpiryTerms = terms };
		const string missing = "CR-NONE";

		Refused(await Client.Invoices.CreateConditionalRulesAsync(id, new ConditionalRules
		{
			Rules = new List<Rules> { new() { ConditionalRuleType = ConditionalRuleType.AutoCancel, RuleExpiryTerms = terms } }
		}), HttpStatusCode.InternalServerError);
		Ok(await Client.Invoices.ListConditionalRulesAsync(id));
		Refused(await Client.Invoices.GetConditionalRuleAsync(id, missing), HttpStatusCode.BadRequest);
		Refused(await Client.Invoices.UpdateConditionalRuleAsync(id, missing, rule), HttpStatusCode.BadRequest);
		Refused(await Client.Invoices.DeleteConditionalRuleAsync(id, missing), HttpStatusCode.BadRequest);

		Refused(await Client.Invoices.CancelRemindersAsync(id), HttpStatusCode.UnprocessableEntity,
			issue: "AUTOMATIC_REMINDERS_CANCELLATION_NOT_APPLICABLE");
		Ok(await Client.Invoices.DeleteAsync(id));
	}

	[Test]
	public async Task AccountingConnectionsAreNotServedByTheSandbox()
	{
		var id = await CreateAsync(Draft());

		Refused(await Client.Invoices.ListAccountingConnectionsAsync(), HttpStatusCode.NotFound);
		Refused(await Client.Invoices.GetAccountingConnectionsAsync(id), HttpStatusCode.NotFound);
		Ok(await Client.Invoices.DeleteAsync(id));
	}

	private static Invoice Draft() => new()
	{
		Detail = new InvoiceDetail { CurrencyCode = PayPalCurrencies.Usd },
		PrimaryRecipients = new List<RecipientInfo> { new() { BillingInfo = new BillingInfo { EmailAddress = "jane.doe@example.com" } } },
		Items = new List<InvoiceItem> { new() { Name = "Test item", Quantity = "1", UnitAmount = Usd("10.00") } }
	};

	private static async Task<string> CreateAsync(Invoice invoice) =>
		Ok(await Client.Invoices.CreateAsync(invoice, new PayPalRequestOptions { Prefer = "return=representation" })).Value!.Id!;

	private static async Task<string> CreateSentAsync()
	{
		var id = await CreateAsync(Draft());
		Ok(await Client.Invoices.SendAsync(id, Quietly));
		return id;
	}
}
