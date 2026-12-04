using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The amount range.</summary>
public class AmountRange
{
    /// <summary>The lower limit of the amount range.</summary>
    [JsonProperty("lower_amount")]
    public Money? LowerAmount { get; set; }

    /// <summary>The upper limit of the amount range.</summary>
    [JsonProperty("upper_amount")]
    public Money? UpperAmount { get; set; }
}
