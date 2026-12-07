using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Subscriptions in the sandbox. A buyer has to approve one before it can be changed.</summary>
public class SubscriptionsTests : TestsBase
{
	[Test]
	public async Task ASubscriptionAwaitingApprovalCanBeReadButNotChanged()
	{
		var plan = await PlansTests.CreatePlanAsync();
		var created = Ok(await Client.Subscriptions.CreateAsync(new SubscriptionRequestPost
		{
			PlanId = plan,
			Subscriber = new SubscriberRequest { EmailAddress = "jane.doe@example.com" }
		})).Value!;
		var id = created.Id!;
		Assert.That(created.Links!.Select(link => link.Rel), Does.Contain("approve"));
		Ok(await Client.Subscriptions.GetAsync(id));
		Ok(await Client.Subscriptions.ListAsync());

		const string reason = "Integration test";
		Missing(await Client.Subscriptions.PatchAsync(id, new List<Patch> { new() { Op = PatchOp.Add, Path = "/custom_id", Value = "1" } }));
		Missing(await Client.Subscriptions.ReviseAsync(id, new SubscriptionReviseRequest { PlanId = plan }));
		Refused(await Client.Subscriptions.ActivateAsync(id, new SubscriptionActivateRequest { Reason = reason }),
			HttpStatusCode.UnprocessableEntity, issue: "SESSION_STATE_NOT_VALID");
		Missing(await Client.Subscriptions.SuspendAsync(id, new SubscriptionSuspendRequest { Reason = reason }));
		Missing(await Client.Subscriptions.CaptureAsync(id,
			new SubscriptionCaptureRequest { Note = reason, CaptureType = "OUTSTANDING_BALANCE", Amount = Usd("1.00") }));
		Missing(await Client.Subscriptions.ListTransactionsAsync(id, Time(DateTime.UtcNow.AddDays(-7)), Time(DateTime.UtcNow)));
		Missing(await Client.Subscriptions.CancelAsync(id, new SubscriptionCancelRequest { Reason = reason }));
	}

	private static void Missing(PayPalResponse response) => Refused(response, HttpStatusCode.NotFound, issue: "INVALID_RESOURCE_ID");
}
