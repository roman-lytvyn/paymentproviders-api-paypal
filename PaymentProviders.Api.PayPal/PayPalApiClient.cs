using PaymentProviders.Api.Core;
using PaymentProviders.Api.PayPal.Services;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal;

/// <summary>
/// Entry point of the PayPal REST API. Each resource is a property with its operations; every call returns a
/// <see cref="PayPalResponse{T}"/> and never throws for API errors. The client signs in with the client ID and
/// secret on its own and reuses the access token until it expires, so create it once and share it.
/// </summary>
public sealed partial class PayPalApiClient
{
	/// <summary>Tokens for the browser.</summary>
	public AuthenticationService Authentication { get; }

	/// <summary>Creates the client.</summary>
	/// <param name="settings">Credentials and environment.</param>
	/// <param name="logger">Receives every request and response, including the credentials.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public PayPalApiClient(PayPalApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ClientId))
			throw new ArgumentException("ClientId is required.", nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.ClientSecret))
			throw new ArgumentException("ClientSecret is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var logHandler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var bodyHandler = new PayPalJsonBodyHandler(logHandler);
		var baseAddress = new Uri(settings.Environment == PayPalEnvironment.Live
			? "https://api-m.paypal.com"
			: "https://api-m.sandbox.paypal.com");
		var authHandler = new PayPalAuthHandler(settings.ClientId, settings.ClientSecret, baseAddress, bodyHandler);
		var httpClient = new HttpClient(authHandler) { BaseAddress = baseAddress };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.PayPal", typeof(PayPalApiClient).Assembly.GetName().Version?.ToString(3)));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		var transport = new PayPalTransport(settings, httpClient);
		Authentication = new AuthenticationService(transport);
		CreateServices(transport);
	}

	/// <summary>Creates a client for the sandbox, or for the live environment when asked to.</summary>
	public static PayPalApiClient Create(string clientId, string clientSecret, PayPalEnvironment environment = PayPalEnvironment.Sandbox) =>
		new(new PayPalApiSettings { ClientId = clientId, ClientSecret = clientSecret, Environment = environment });
}
