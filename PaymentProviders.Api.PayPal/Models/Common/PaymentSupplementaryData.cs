using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The supplementary data.</summary>
public class PaymentSupplementaryData
{
    /// <summary>Identifiers related to a specific resource.</summary>
    [JsonProperty("related_ids")]
    public RelatedIds? RelatedIds { get; set; }
}
