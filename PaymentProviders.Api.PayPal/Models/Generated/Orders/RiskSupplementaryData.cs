using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional information necessary to evaluate the risk profile of a transaction.</summary>
public class RiskSupplementaryData
{
    /// <summary>Profile information of the sender or receiver.</summary>
    [JsonProperty("customer")]
    public ParticipantMetadata? Customer { get; set; }
}
