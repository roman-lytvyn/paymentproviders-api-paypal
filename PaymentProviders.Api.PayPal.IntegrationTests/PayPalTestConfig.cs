namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>
/// Credentials of the PayPal sandbox app the integration tests run against. They come from the
/// <c>PAYPAL_CLIENT_ID</c> and <c>PAYPAL_CLIENT_SECRET</c> environment variables, or from a <c>key.txt</c> file next to
/// the test assembly with the client ID on the first line and the secret on the second. The tests only ever call the
/// sandbox, so live credentials are refused by PayPal.
/// </summary>
public static class PayPalTestConfig
{
	public static (string ClientId, string ClientSecret)? Credentials
	{
		get
		{
			var clientId = Environment.GetEnvironmentVariable("PAYPAL_CLIENT_ID");
			var secret = Environment.GetEnvironmentVariable("PAYPAL_CLIENT_SECRET");
			if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(secret))
			{
				var lines = ReadKeyFile();
				if (lines.Length < 2)
					return null;
				clientId = lines[0];
				secret = lines[1];
			}

			return (clientId.Trim(), secret.Trim());
		}
	}

	private static string[] ReadKeyFile()
	{
		var path = Path.Combine(AppContext.BaseDirectory, "key.txt");
		if (!File.Exists(path))
			path = "key.txt";
		return File.Exists(path) ? File.ReadAllLines(path).Where(line => !string.IsNullOrWhiteSpace(line)).ToArray() : Array.Empty<string>();
	}
}
