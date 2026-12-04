using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Invoices in the sandbox.</summary>
public class InvoicesTests : TestsBase
{
	private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47 };

	[Test]
	public async Task ASentInvoiceHasAQrCodeAndCanBeCancelled()
	{
		var id = await CreateDraftAsync();
		var quietly = new Notification { SendToRecipient = false, SendToInvoicer = false };
		var sent = await Client.Invoices.SendAsync(id, quietly);
		Assert.That(sent.IsSuccess, Is.True, Describe(sent));

		try
		{
			var qrCode = await Client.Invoices.GenerateQrCodeAsync(id, new InvoiceQrCodeRequest { Width = 150, Height = 150 });
			Assert.That(qrCode.IsSuccess, Is.True, Describe(qrCode));
			Assert.That(qrCode.Value!.Take(4), Is.EqualTo(PngSignature));
		}
		finally
		{
			var cancelled = await Client.Invoices.CancelAsync(id, quietly);
			Assert.That(cancelled.IsSuccess, Is.True, Describe(cancelled));
		}
	}

	private async Task<string> CreateDraftAsync()
	{
		var number = await Client.Invoices.GenerateNextNumberAsync();
		Assert.That(number.IsSuccess, Is.True, Describe(number));

		var created = await Client.Invoices.CreateAsync(new Invoice
		{
			Detail = new InvoiceDetail { CurrencyCode = "USD", InvoiceNumber = number.Value!.InvoiceNumberValue },
			Items = new List<InvoiceItem> { new() { Name = "Test item", Quantity = "1", UnitAmount = new Money { CurrencyCode = "USD", Value = "1.00" } } }
		}, new PayPalRequestOptions { Prefer = "return=representation" });
		Assert.That(created.IsSuccess, Is.True, Describe(created));
		return created.Value!.Id!;
	}

	[Test]
	public async Task ADraftInvoiceCanBeCreatedAndDeleted()
	{
		var id = await CreateDraftAsync();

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
}
