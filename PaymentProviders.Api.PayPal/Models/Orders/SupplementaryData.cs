using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Supplementary data about a payment. This object passes information that can be used to improve risk assessments and processing costs, for example, by providing Level 2 and Level 3 payment data.</summary>
public class SupplementaryData
{
    /// <summary>Merchants and partners can add Level 2 and 3 data to payments to reduce risk and payment processing costs. For more information about processing payments, see checkout or multiparty checkout.</summary>
    [JsonProperty("card")]
    public CardSupplementaryData? Card { get; set; }

    /// <summary>Merchants and partners can add additional customer parameters that can help with better fraud protection and reduced risk for unbranded card payments.</summary>
    [JsonProperty("risk")]
    public RiskSupplementaryData? Risk { get; set; }
}
