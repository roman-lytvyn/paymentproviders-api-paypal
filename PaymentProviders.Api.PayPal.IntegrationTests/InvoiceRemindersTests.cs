using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Automatic invoice reminders in the sandbox. They are set up once per account.</summary>
public class InvoiceRemindersTests : TestsBase
{
	[Test]
	public async Task AReminderConfigurationCanBeReadChangedAndSwitched()
	{
		var setup = await Client.InvoiceReminders.SetupAsync(new InvoiceAutoReminderConfigSetup());
		if (!setup.IsSuccess)
			Refused(setup, HttpStatusCode.UnprocessableEntity, issue: "REMINDER_SETUP_ALREADY_COMPLETED");
		var configuration = Ok(await Client.InvoiceReminders.ListAsync()).Value!.Configurations![0];
		var id = configuration.Id!;

		Assert.That(Ok(await Client.InvoiceReminders.GetAsync(id)).Value!.Type, Is.EqualTo(configuration.Type));
		Ok(await Client.InvoiceReminders.UpdateAsync(id, configuration));

		// Suspending fails when the reminder is already off, so it is switched on first and then put back.
		await Client.InvoiceReminders.ResumeAsync(id);
		Ok(await Client.InvoiceReminders.SuspendAsync(id));
		Ok(await Client.InvoiceReminders.ResumeAsync(id));
		if (configuration.Status != "ACTIVE")
			Ok(await Client.InvoiceReminders.SuspendAsync(id));
	}
}
