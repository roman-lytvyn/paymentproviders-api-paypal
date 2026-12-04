namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the PayPal sandbox. They are skipped (not failed) when no credentials are
/// configured.
/// </summary>
public abstract class TestsBase
{
	private PayPalApiClient? _client;

	/// <summary>A sandbox client with the configured credentials.</summary>
	protected PayPalApiClient Client
	{
		get
		{
			var credentials = PayPalTestConfig.Credentials;
			if (credentials == null)
				Assert.Ignore("Set PAYPAL_CLIENT_ID and PAYPAL_CLIENT_SECRET (or put them into key.txt) to sandbox credentials to run the integration tests.");
			return _client ??= PayPalApiClient.Create(credentials!.Value.ClientId, credentials.Value.ClientSecret);
		}
	}

	protected static string Describe(PayPalResponse response) =>
		response.Error == null ? "(no error)" : $"{(int)response.StatusCode} {response.Error.Name}: {response.Error.Message} (debug id {response.DebugId})";
}
