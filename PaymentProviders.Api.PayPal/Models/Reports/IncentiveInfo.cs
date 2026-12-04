using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The incentive details.</summary>
public class IncentiveInfo
{
    /// <summary>An array of incentive details.</summary>
    [JsonProperty("incentive_details")]
    public List<IncentiveDetail>? IncentiveDetails { get; set; }
}
