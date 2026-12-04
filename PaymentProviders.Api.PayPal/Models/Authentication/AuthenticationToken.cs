using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>OAuth token.</summary>
public class AuthenticationToken
{
	/// <summary>Access token.</summary>
	[JsonProperty("access_token")]
	public string? AccessToken { get; set; }

	/// <summary>Type of access token.</summary>
	[JsonProperty("token_type")]
	public string? TokenType { get; set; }

	/// <summary>Time in seconds before the access token expires.</summary>
	[JsonProperty("expires_in")]
	public long? ExpiresIn { get; set; }

	/// <summary>List of scopes granted. This is a space-delimited list of strings.</summary>
	[JsonProperty("scope")]
	public string? Scope { get; set; }

	/// <summary>
	/// An ID token response type is of JSON Web Token (JWT) that contains claims about the identity of the
	/// authenticated user.
	/// </summary>
	[JsonProperty("id_token")]
	public string? IdToken { get; set; }

	[JsonProperty("app_id")]
	public string? AppId { get; set; }

	[JsonProperty("nonce")]
	public string? Nonce { get; set; }
}
