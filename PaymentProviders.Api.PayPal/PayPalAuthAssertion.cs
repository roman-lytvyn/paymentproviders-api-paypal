using System.Text;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal;

/// <summary>
/// Builds the unsigned JSON Web Token of the <c>PayPal-Auth-Assertion</c> header, which identifies the merchant a
/// partner acts on behalf of. The merchant's consent is required.
/// </summary>
public static class PayPalAuthAssertion
{
	/// <summary>Identifies the merchant by payer ID, which PayPal recommends over the email address.</summary>
	public static string ForPayerId(string clientId, string payerId) => Build(clientId, "payer_id", payerId);

	/// <summary>Identifies the merchant by email address.</summary>
	public static string ForEmail(string clientId, string email) => Build(clientId, "email", email);

	private static string Build(string clientId, string claim, string value)
	{
		var header = new Dictionary<string, string> { ["alg"] = "none" };
		var payload = new Dictionary<string, string> { ["iss"] = clientId, [claim] = value };
		return Encode(header) + "." + Encode(payload) + ".";
	}

	private static string Encode(Dictionary<string, string> part) =>
		Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(part)));
}
