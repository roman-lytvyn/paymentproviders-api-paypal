using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>This section contains the details about the fund movement of the parties ,time , direction and the reason for it.</summary>
public class FundMovement
{
    /// <summary>The affected party in the money movement.</summary>
    /// <seealso cref="FundMovementParty"/>
    [JsonProperty("party")]
    public string? Party { get; set; }

    /// <summary>The amount transferred as part of the money movement.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The asset transferred as part of the money movement.</summary>
    [JsonProperty("asset")]
    public Cryptocurrency? Asset { get; set; }

    /// <summary>The date and time when the money movement was initiated, in Internet date and time format.</summary>
    [JsonProperty("initiated_time")]
    public string? InitiatedTime { get; set; }

    /// <summary>The type of the money movement.</summary>
    /// <seealso cref="FundMovementType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The reason for the fund movement.</summary>
    /// <seealso cref="FundMovementReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
