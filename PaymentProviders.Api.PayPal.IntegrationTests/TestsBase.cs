using System.Globalization;
using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the PayPal sandbox. They are skipped (not failed) when no credentials are
/// configured.
/// </summary>
public abstract class TestsBase
{
	private static PayPalApiClient? _client;

	/// <summary>A sandbox client with the configured credentials, shared so that all tests sign in once.</summary>
	protected static PayPalApiClient Client
	{
		get
		{
			var credentials = PayPalTestConfig.Credentials;
			if (credentials == null)
				Assert.Ignore("Set PAYPAL_CLIENT_ID and PAYPAL_CLIENT_SECRET (or put them into key.txt) to sandbox credentials to run the integration tests.");
			return _client ??= new PayPalApiClient(
				new PayPalApiSettings { ClientId = credentials!.Value.ClientId, ClientSecret = credentials.Value.ClientSecret },
				innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>Fails the test unless PayPal accepted the call.</summary>
	protected static T Ok<T>(T response) where T : PayPalResponse
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		return response;
	}

	/// <summary>Fails the test unless PayPal refused the call with this status and, when given, this error name and issue.</summary>
	protected static void Refused(PayPalResponse response, HttpStatusCode status, string? errorName = null, string? issue = null)
	{
		Assert.That(response.StatusCode, Is.EqualTo(status), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
		if (errorName != null)
			Assert.That(response.Error!.Name, Is.EqualTo(errorName), Describe(response));
		if (issue != null)
			Assert.That(response.Error!.Details?.Select(detail => detail.Issue), Does.Contain(issue), Describe(response));
	}

	protected static Money Usd(string value) => new() { CurrencyCode = PayPalCurrencies.Usd, Value = value };

	protected static string Time(DateTime utc) => utc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);

	protected static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid():N}";

	protected static string Describe(PayPalResponse response) =>
		response.Error == null ? "(no error)" : $"{(int)response.StatusCode} {response.Error.Name}: {response.Error.Message} (debug id {response.DebugId})";
}
