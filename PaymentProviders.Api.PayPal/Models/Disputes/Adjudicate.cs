using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A request to settle a dispute in either the customer's or merchant's favor.</summary>
public class Adjudicate
{
    /// <summary>The outcome of the adjudication.</summary>
    /// <seealso cref="AdjudicateAdjudicationOutcome"/>
    [JsonProperty("adjudication_outcome")]
    public string? AdjudicationOutcome { get; set; }
}
