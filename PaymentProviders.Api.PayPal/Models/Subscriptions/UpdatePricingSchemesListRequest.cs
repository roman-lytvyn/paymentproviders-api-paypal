using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The update pricing scheme request details.</summary>
public class UpdatePricingSchemesListRequest
{
    /// <summary>An array of pricing schemes.</summary>
    [JsonProperty("pricing_schemes")]
    public List<UpdatePricingSchemeRequest>? PricingSchemes { get; set; }
}
