using System.Net;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Sign-in against the sandbox.</summary>
public class AuthenticationTests : TestsBase
{
	[Test]
	public async Task AClientTokenForTheBrowserIsIssued()
	{
		var result = await Client.Authentication.GenerateClientTokenAsync(new[] { "example.com" });

		Assert.That(result.IsSuccess, Is.True, Describe(result));
		Assert.That(result.Value!.AccessToken, Is.Not.Null.And.Not.Empty);
	}

	[Test]
	public async Task AnIdTokenForAPayerIsIssued()
	{
		var result = await Client.Authentication.GenerateIdTokenAsync();

		Assert.That(result.IsSuccess, Is.True, Describe(result));
		Assert.That(result.Value!.IdToken, Is.Not.Null.And.Not.Empty);
	}

	[Test]
	public async Task WrongCredentialsAreAnError()
	{
		var result = await PayPalApiClient.Create("wrong", "wrong").Orders.GetAsync("MISSING-ORDER");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), Describe(result));
		Assert.That(result.Error!.Name, Is.EqualTo("invalid_client"));
	}
}
