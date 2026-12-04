using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A merchant- or customer-submitted evidence document. evidence_info is expected for PROOF_OF_FULFILLMENT,PROOF_OF_REFUND and PROOF_OF_RETURN evidence types. documents and notes can be given for rest of the evidence types.</summary>
public class Evidence
{
    /// <summary>The evidence type.</summary>
    /// <seealso cref="EvidenceType"/>
    [JsonProperty("evidence_type")]
    public string? EvidenceType { get; set; }

    /// <summary>The evidence-related information.</summary>
    [JsonProperty("evidence_info")]
    public EvidenceInfo? EvidenceInfo { get; set; }

    /// <summary>An array of evidence documents.</summary>
    [JsonProperty("documents")]
    public List<Document>? Documents { get; set; }

    /// <summary>Any evidence-related notes.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>The source of the evidence.</summary>
    /// <seealso cref="EvidenceSource"/>
    [JsonProperty("source")]
    public string? Source { get; set; }

    /// <summary>The date and time when the evidence was received, in Internet date and time format.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>The item ID. If the merchant provides multiple pieces of evidence and the transaction has multiple item IDs, the merchant can use this value to associate a piece of evidence with an item ID.</summary>
    [JsonProperty("item_id")]
    public string? ItemId { get; set; }

    /// <summary>The item type for which the evidence is requested or submitted.</summary>
    /// <seealso cref="ItemType"/>
    [JsonProperty("item_type")]
    public string? ItemType { get; set; }

    /// <summary>The action details for the information. Includes additional information such as the action for which the evidence was requested/submitted, and whether the evidence is mandatory for the corresponding action.</summary>
    [JsonProperty("action_info")]
    public ActionInfo? ActionInfo { get; set; }

    /// <summary>The dispute life cycle stage for the evidence.</summary>
    /// <seealso cref="DisputeLifecycleStage"/>
    [JsonProperty("dispute_life_cycle_stage")]
    public string? DisputeLifeCycleStage { get; set; }
}
