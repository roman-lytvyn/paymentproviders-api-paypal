using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The allowed response options when the merchant makes offer to the customer.</summary>
public class MakeOfferResponseOptions
{
    /// <summary>The types of offer the merchant can offer the customer.</summary>
    /// <seealso cref="OfferType"/>
    [JsonProperty("offer_types")]
    public List<string>? OfferTypes { get; set; }
}
