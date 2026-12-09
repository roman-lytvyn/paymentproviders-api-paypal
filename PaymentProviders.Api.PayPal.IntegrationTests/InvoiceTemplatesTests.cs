using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Invoice templates in the sandbox.</summary>
public class InvoiceTemplatesTests : TestsBase
{
	[Test]
	public async Task ATemplateCanBeCreatedReadChangedAndDeleted()
	{
		var id = Ok(await Client.InvoiceTemplates.CreateAsync(NewTemplate(), new PayPalRequestOptions { Prefer = "return=representation" })).Value!.Id!;

		try
		{
			Ok(await Client.InvoiceTemplates.GetAsync(id));
			Ok(await Client.InvoiceTemplates.UpdateAsync(id, NewTemplate()));
			Ok(await Client.InvoiceTemplates.ListAsync());
		}
		finally
		{
			Ok(await Client.InvoiceTemplates.DeleteAsync(id));
		}
	}

	private static Template NewTemplate() => new()
	{
		Name = Unique("tpl")[..20],
		TemplateInfo = new TemplateInfo { Detail = new TemplateDetail { CurrencyCode = PayPalCurrencies.Usd } }
	};
}
