using System.Net;
using System.Text;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.UnitTests;

public class AuthenticationTests
{
	[Test]
	public async Task SignsInOnceAndReusesTheToken()
	{
		var stub = new StubHandler();
		var client = stub.Client();

		await client.Orders.GetAsync("ORDER-1");
		await client.Orders.GetAsync("ORDER-2");

		Assert.That(stub.TokenRequests, Has.Count.EqualTo(1));
		Assert.That(stub.TokenRequests[0].Headers.Authorization!.ToString(),
			Is.EqualTo("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("client-id:client-secret"))));
		Assert.That(stub.TokenBodies[0], Is.EqualTo("grant_type=client_credentials"));
		Assert.That(stub.Requests.Select(r => r.Headers.Authorization!.ToString()), Is.All.EqualTo("Bearer token-1"));
	}

	[Test]
	public async Task ParallelCallsShareOneSignIn()
	{
		var stub = new StubHandler();
		var client = stub.Client();

		await Task.WhenAll(Enumerable.Range(0, 10).Select(i => client.Orders.GetAsync("ORDER-" + i)));

		Assert.That(stub.TokenRequests, Has.Count.EqualTo(1));
	}

	[TestCase(PayPalEnvironment.Sandbox, "api-m.sandbox.paypal.com")]
	[TestCase(PayPalEnvironment.Live, "api-m.paypal.com")]
	public async Task CallsTheHostOfTheEnvironment(PayPalEnvironment environment, string host)
	{
		var stub = new StubHandler();

		await stub.Client(environment).Orders.GetAsync("ORDER-1");

		Assert.That(stub.TokenRequests[0].RequestUri!.Host, Is.EqualTo(host));
		Assert.That(stub.Requests[0].RequestUri!.AbsoluteUri, Is.EqualTo($"https://{host}/v2/checkout/orders/ORDER-1"));
	}

	[Test]
	public async Task AnExpiredTokenIsReplaced()
	{
		var stub = new StubHandler { Token = () => StubHandler.Json(HttpStatusCode.OK, "{\"access_token\":\"short\",\"expires_in\":30}") };
		var client = stub.Client();

		await client.Orders.GetAsync("ORDER-1");
		await client.Orders.GetAsync("ORDER-2");

		Assert.That(stub.TokenRequests, Has.Count.EqualTo(2));
	}

	[Test]
	public async Task ARejectedCallIsRepeatedOnceWithANewToken()
	{
		var issued = 0;
		var sent = new List<string>();
		var stub = new StubHandler(request =>
		{
			sent.Add(request.Headers.Authorization!.ToString());
			return sent.Count == 1
				? StubHandler.Json(HttpStatusCode.Unauthorized, "{\"name\":\"AUTHENTICATION_FAILURE\"}")
				: StubHandler.Json(HttpStatusCode.OK, "{}");
		})
		{
			Token = () => StubHandler.Json(HttpStatusCode.OK, $"{{\"access_token\":\"token-{++issued}\",\"expires_in\":32400}}")
		};

		var result = await stub.Client().Disputes.SendMessageAsync("PP-D-1", new SendMessageRequest { Message = "hello" });

		Assert.That(result.IsSuccess, Is.True);
		Assert.That(sent, Is.EqualTo(new[] { "Bearer token-1", "Bearer token-2" }));
		Assert.That(stub.Bodies[0], Does.Contain("hello"));
		Assert.That(stub.Bodies[1], Is.EqualTo(stub.Bodies[0]));
		Assert.That(stub.ContentTypes[1], Is.EqualTo(stub.ContentTypes[0]));
	}

	[Test]
	public async Task ASecondRejectionIsReturnedAsTheError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Unauthorized, "{\"name\":\"AUTHENTICATION_FAILURE\"}"));
		var client = stub.Client();

		var result = await client.Orders.GetAsync("ORDER-1");
		await client.Orders.GetAsync("ORDER-2");

		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(result.Error!.Name, Is.EqualTo("AUTHENTICATION_FAILURE"));
		Assert.That(stub.TokenRequests, Has.Count.EqualTo(4));
		Assert.That(stub.Requests, Has.Count.EqualTo(4));
	}

	[Test]
	public async Task AFailedSignInIsReturnedAsTheError()
	{
		var stub = new StubHandler
		{
			Token = () =>
			{
				var response = StubHandler.Json(HttpStatusCode.Unauthorized, "{\"error\":\"invalid_client\",\"error_description\":\"Client Authentication failed\"}");
				response.Headers.Add("PayPal-Debug-Id", "debug-1");
				return response;
			}
		};

		var result = await stub.Client().Orders.GetAsync("ORDER-1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
		Assert.That(result.Error!.Name, Is.EqualTo("invalid_client"));
		Assert.That(result.Error.Message, Is.EqualTo("Client Authentication failed"));
		Assert.That(result.DebugId, Is.EqualTo("debug-1"));
		Assert.That(stub.Requests, Is.Empty);
	}

	[Test]
	public async Task AFailedSignInIsReturnedByHandWrittenCallsToo()
	{
		var stub = new StubHandler { Token = () => StubHandler.Json(HttpStatusCode.Unauthorized, "{\"error\":\"invalid_client\"}") };

		var result = await stub.Client().Disputes.SendMessageAsync("PP-D-1", new SendMessageRequest { Message = "hello" });

		Assert.That(result.Error!.Name, Is.EqualTo("invalid_client"));
		Assert.That(stub.Requests, Is.Empty);
	}

	[Test]
	public async Task AnOwnAccessTokenSkipsTheSignIn()
	{
		var stub = new StubHandler();

		await stub.Client().Identity.GetUserInfoAsync(new PayPalRequestOptions { AccessToken = "user-token" });

		Assert.That(stub.TokenRequests, Is.Empty);
		Assert.That(stub.Requests[0].Headers.Authorization!.ToString(), Is.EqualTo("Bearer user-token"));
	}

	[Test]
	public async Task AClientTokenIsRequestedWithTheCredentials()
	{
		var stub = new StubHandler();

		var result = await stub.Client().Authentication.GenerateClientTokenAsync(new[] { "example.com", "shop.example.com" },
			new PayPalRequestOptions { AccessToken = "user-token" });

		Assert.That(result.Value!.AccessToken, Is.EqualTo("token-1"));
		Assert.That(stub.TokenRequests, Has.Count.EqualTo(1));
		Assert.That(stub.TokenRequests[0].Headers.GetValues("Authorization"),
			Is.EqualTo(new[] { "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("client-id:client-secret")) }));
		Assert.That(stub.TokenBodies[0],
			Is.EqualTo("grant_type=client_credentials&response_type=client_token&domains%5B%5D=example.com%2Cshop.example.com"));
	}

	[TestCase(null, "grant_type=client_credentials&response_type=id_token")]
	[TestCase("CUSTOMER-1", "grant_type=client_credentials&response_type=id_token&target_customer_id=CUSTOMER-1")]
	public async Task AnIdTokenIsRequestedForAPayer(string? customerId, string body)
	{
		var stub = new StubHandler { Token = () => StubHandler.Json(HttpStatusCode.OK, "{\"access_token\":\"a\",\"id_token\":\"i\",\"expires_in\":900}") };

		var result = await stub.Client().Authentication.GenerateIdTokenAsync(customerId);

		Assert.That(result.Value!.IdToken, Is.EqualTo("i"));
		Assert.That(result.Value.ExpiresIn, Is.EqualTo(900));
		Assert.That(stub.TokenBodies, Is.EqualTo(new[] { body }));
	}

	[Test]
	public void CredentialsAreRequired()
	{
		Assert.Throws<ArgumentException>(() => PayPalApiClient.Create("", "secret"));
		Assert.Throws<ArgumentException>(() => PayPalApiClient.Create("id", " "));
	}

	[Test]
	public void AuthAssertionNamesTheMerchant()
	{
		var parts = PayPalAuthAssertion.ForPayerId("client-id", "MERCHANT1").Split('.');

		Assert.That(parts, Has.Length.EqualTo(3));
		Assert.That(Decode(parts[0]), Is.EqualTo("{\"alg\":\"none\"}"));
		Assert.That(Decode(parts[1]), Is.EqualTo("{\"iss\":\"client-id\",\"payer_id\":\"MERCHANT1\"}"));
		Assert.That(parts[2], Is.Empty);
		Assert.That(Decode(PayPalAuthAssertion.ForEmail("client-id", "jane.doe@example.com").Split('.')[1]),
			Is.EqualTo("{\"iss\":\"client-id\",\"email\":\"jane.doe@example.com\"}"));
	}

	private static string Decode(string value) => Encoding.UTF8.GetString(Convert.FromBase64String(value));
}
