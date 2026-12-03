using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The incentive details.</summary>
public class IncentiveDetail
{
    /// <summary>The type of incentive, such as a special offer or coupon.</summary>
    [JsonProperty("incentive_type")]
    public string? IncentiveType { get; set; }

    /// <summary>The code that identifies an incentive, such as a coupon.</summary>
    [JsonProperty("incentive_code")]
    public string? IncentiveCode { get; set; }

    /// <summary>The incentive amount.</summary>
    [JsonProperty("incentive_amount")]
    public Money? IncentiveAmount { get; set; }

    /// <summary>The incentive program code that identifies a merchant loyalty or incentive program.</summary>
    [JsonProperty("incentive_program_code")]
    public string? IncentiveProgramCode { get; set; }
}
