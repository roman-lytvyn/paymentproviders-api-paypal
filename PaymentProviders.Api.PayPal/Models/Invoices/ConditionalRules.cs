using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The conditional rules associated with an invoice. Conditional rules define automated actions or adjustments that apply to an invoice based on specific conditions, such as early payment discounts, or auto cancellation.</summary>
public class ConditionalRules
{
    /// <summary>The list of conditional rules created by the merchant.</summary>
    [JsonProperty("rules")]
    public List<Rules>? Rules { get; set; }

    /// <summary>HATEOAS link of the created resource.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
