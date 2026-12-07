using System.Net;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>The user info endpoint takes the token of a signed-in buyer.</summary>
public class IdentityTests : TestsBase
{
	[Test]
	public async Task UserInfoIsRefusedForTheApplicationItself()
	{
		Refused(await Client.Identity.GetUserInfoAsync(), HttpStatusCode.Unauthorized);
	}
}
