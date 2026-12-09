using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Payouts in the sandbox, with sandbox money.</summary>
public class PayoutsTests : TestsBase
{
	[Test]
	public async Task AnUnclaimedPayoutCanBeReadAndCancelled()
	{
		var batch = Ok(await Client.Payouts.CreateAsync(new CreatePayoutRequest
		{
			SenderBatchHeader = new SenderBatchHeader { SenderBatchId = Unique("batch")[..30] },
			Items = new List<PayoutItemRequest>
			{
				new()
				{
					RecipientType = PayoutRecipientType.Email,
					// Nobody has an account with this address, so the payout stays unclaimed.
					Receiver = Unique("nobody") + "@example.com",
					Amount = new Currency { CurrencyValue = PayPalCurrencies.Usd, Value = "1.00" },
					SenderItemId = "1"
				}
			}
		})).Value!.BatchHeader!.PayoutBatchId!;

		var read = Ok(await Client.Payouts.GetAsync(batch)).Value!;
		for (var attempt = 0; attempt < 36 && read.BatchHeader!.BatchStatus != PayoutBatchStatus.Success; attempt++)
		{
			await Task.Delay(TimeSpan.FromSeconds(5));
			read = Ok(await Client.Payouts.GetAsync(batch)).Value!;
		}

		Assert.That(read.BatchHeader!.BatchStatus, Is.EqualTo(PayoutBatchStatus.Success), "The sandbox did not process the batch in time.");
		var item = read.Items![0].PayoutItemId!;
		Ok(await Client.Payouts.GetItemAsync(item));
		// The sandbox answers a cancellation with a 500 now and then, so a server error is tried again.
		var cancelled = await Client.Payouts.CancelItemAsync(item);
		for (var attempt = 0; attempt < 3 && (int)cancelled.StatusCode >= 500; attempt++)
		{
			await Task.Delay(TimeSpan.FromSeconds(5));
			cancelled = await Client.Payouts.CancelItemAsync(item);
		}
		if ((int)cancelled.StatusCode >= 500)
			Assert.Inconclusive($"The sandbox could not cancel the payout item: {Describe(cancelled)}");
		Ok(cancelled);
	}
}
