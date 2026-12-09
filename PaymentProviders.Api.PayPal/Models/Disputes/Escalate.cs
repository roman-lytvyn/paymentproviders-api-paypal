using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A merchant request to escalate a dispute, by ID, to a PayPal claim.</summary>
public class Escalate
{
    /// <summary>The notes about the escalation of the dispute to a claim.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    [JsonProperty("buyer_escalation_reason")]
    public dynamic? BuyerEscalationReason { get; set; }
}
