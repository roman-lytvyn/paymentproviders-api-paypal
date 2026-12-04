using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The Money movement details with party.</summary>
public class MoneyMovement
{
    /// <summary>The affected party in the money movement.</summary>
    /// <seealso cref="MoneyMovementAffectedParty"/>
    [JsonProperty("affected_party")]
    public string? AffectedParty { get; set; }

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
    /// <seealso cref="MoneyMovementType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The reason for the money movement.</summary>
    /// <seealso cref="MoneyMovementReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
