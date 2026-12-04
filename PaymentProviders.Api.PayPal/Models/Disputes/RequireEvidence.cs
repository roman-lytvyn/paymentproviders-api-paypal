using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Sandbox only. Updates the state of a dispute, by ID, to either <c>WAITING_FOR_BUYER_RESPONSE</c> or <c>WAITING_FOR_SELLER_RESPONSE</c>. This state change enables either the customer or merchant to submit evidence for the dispute. Specify an <c>action</c> value in the JSON request body to indicate whether the state change enables the customer or merchant to submit evidence.</summary>
public class RequireEvidence
{
    /// <summary>The action. Indicates whether the state change enables the customer or merchant to submit evidence.</summary>
    /// <seealso cref="RequireEvidenceAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }
}
