using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Partner referrals take a partner account.</summary>
public class PartnerReferralsTests : TestsBase
{
	[Test]
	public async Task ReferralsAreRefusedWithoutAPartnerAccount()
	{
		Refused(await Client.PartnerReferrals.CreateAsync(new ReferralData
		{
			TrackingId = Unique("referral"),
			Products = new List<string> { "EXPRESS_CHECKOUT" },
			LegalConsents = new List<LegalConsent> { new() { Type = "SHARE_DATA_CONSENT", Granted = true } }
		}), HttpStatusCode.Forbidden, "NOT_AUTHORIZED");
		Refused(await Client.PartnerReferrals.GetAsync("MISSING123"), HttpStatusCode.Forbidden, "NOT_AUTHORIZED");
	}
}
