using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The allowed response options when the seller acknowledges that the buyer has returned an item for the dispute.</summary>
public class AcknowledgeReturnItemResponseOptions
{
    /// <summary>The types of response when the merchant acknowledges a returned item.</summary>
    /// <seealso cref="AcknowledgementType"/>
    [JsonProperty("acknowledgement_types")]
    public List<string>? AcknowledgementTypes { get; set; }
}
