using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The evidence-related information.</summary>
public class EvidenceInfo
{
    /// <summary>An array of relevant tracking information for the transaction involved in this dispute.</summary>
    [JsonProperty("tracking_info")]
    public List<TrackingInfo>? TrackingInfo { get; set; }

    /// <summary>An array of refund IDs for the transaction involved in this dispute.</summary>
    [JsonProperty("refund_ids")]
    public List<string>? RefundIds { get; set; }
}
