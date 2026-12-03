using Newtonsoft.Json;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal;

/// <summary>The error PayPal returned.</summary>
public class PayPalError
{
	/// <summary>Name of the error, for example <c>UNPROCESSABLE_ENTITY</c> or <c>invalid_client</c>.</summary>
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	/// <summary>PayPal's internal ID of the failed call.</summary>
	[JsonProperty("debug_id")]
	public string? DebugId { get; set; }

	[JsonProperty("information_link")]
	public string? InformationLink { get; set; }

	/// <summary>What exactly was wrong with the request.</summary>
	[JsonProperty("details")]
	public List<PayPalErrorInfoDetails>? Details { get; set; }

	[JsonProperty("links")]
	public List<LinkDescription>? Links { get; set; }
}
