using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Sends a message about a dispute, by ID, to the other party in the dispute.</summary>
public class SendMessageRequest
{
	[JsonProperty("message")]
	public string? Message { get; set; }
}
