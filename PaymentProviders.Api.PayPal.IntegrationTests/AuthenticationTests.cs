using System.Net;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Sign-in against the sandbox.</summary>
public class AuthenticationTests : TestsBase
{
	[Test]
	public async Task WrongCredentialsAreAnError()
	{
		var result = await PayPalClient.Create("wrong", "wrong").Orders.GetAsync("MISSING-ORDER");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), Describe(result));
		Assert.That(result.Error!.Name, Is.EqualTo("invalid_client"));
	}
}
