using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>
/// Tokens for the browser, issued by the PayPal OAuth 2.0 API. The client signs its own calls without them.
/// </summary>
public sealed class AuthenticationService
{
	private readonly PayPalTransport _transport;

	internal AuthenticationService(PayPalTransport transport) => _transport = transport;

	/// <summary>
	/// A client token is a secure, browser-safe access token generated server-side from your PayPal client ID and
	/// secret. This call returns an <c>access_token</c> which you use as the client token when you initialize the v6
	/// SDK. <paramref name="domains"/> are sent as <c>domains[]</c>.
	/// </summary>
	public Task<PayPalResponse<AuthenticationToken>> GenerateClientTokenAsync(IEnumerable<string>? domains = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		RequestAsync("client_token", "domains[]", domains == null ? null : string.Join(",", domains), requestOptions, cancellationToken);

	/// <summary>
	/// Retrieves a unique ID token for a payer. For a payer who wants to use a saved payment method, pass the
	/// PayPal-generated customer ID as <paramref name="targetCustomerId"/>.
	/// </summary>
	public Task<PayPalResponse<AuthenticationToken>> GenerateIdTokenAsync(string? targetCustomerId = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		RequestAsync("id_token", "target_customer_id", targetCustomerId, requestOptions, cancellationToken);

	private Task<PayPalResponse<AuthenticationToken>> RequestAsync(string responseType, string name, string? value,
		PayPalRequestOptions? requestOptions, CancellationToken cancellationToken)
	{
		var form = new Dictionary<string, string>
		{
			["grant_type"] = "client_credentials",
			["response_type"] = responseType
		};
		if (!string.IsNullOrEmpty(value))
			form[name] = value!;

		var request = new HttpRequestMessage(HttpMethod.Post, "/v1/oauth2/token") { Content = new FormUrlEncodedContent(form) };
		// These tokens are issued for the app itself, so the call is signed with its credentials.
		request.Headers.Authorization = _transport.AppCredentials();

		return _transport.SendRequestAsync<AuthenticationToken>(request, requestOptions, cancellationToken);
	}
}
