using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The dispute summary information.</summary>
public class DisputeInfo
{
    /// <summary>The ID of the dispute.</summary>
    [JsonProperty("dispute_id")]
    public string? DisputeId { get; set; }

    /// <summary>The date and time when the dispute was created, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the dispute was last updated, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>The reason for the item-level dispute. For information about the required information for each dispute reason and associated evidence type, see dispute reasons.</summary>
    /// <seealso cref="DisputeReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The overall status of the dispute, constant for all the parties involved at anytime during the dispute lifecycle.</summary>
    /// <seealso cref="DisputeInfoStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The user specific state of the dispute, could vary between parties during the dispute lifecycle.</summary>
    /// <seealso cref="DisputeState"/>
    [JsonProperty("dispute_state")]
    public string? DisputeState { get; set; }

    /// <summary>The amount in the transaction that the customer originally disputed. Because customers can sometimes dispute only part of the payment, the disputed amount might be different from the total gross or net amount of the original transaction.</summary>
    [JsonProperty("dispute_amount")]
    public Money? DisputeAmount { get; set; }

    /// <summary>The asset in the transaction that the customer disputed.</summary>
    [JsonProperty("dispute_asset")]
    public Cryptocurrency? DisputeAsset { get; set; }

    /// <summary>The stage in the dispute lifecycle.</summary>
    /// <seealso cref="DisputeLifecycleStage"/>
    [JsonProperty("dispute_life_cycle_stage")]
    public string? DisputeLifeCycleStage { get; set; }

    /// <summary>The channel where the customer created the dispute.</summary>
    /// <seealso cref="DisputeChannel"/>
    [JsonProperty("dispute_channel")]
    public string? DisputeChannel { get; set; }

    /// <summary>The date and time by when the customer must respond to the dispute, in Internet date and time format. If the customer does not respond by this date and time, the dispute is closed in the merchant's favor. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("buyer_response_due_date")]
    public string? BuyerResponseDueDate { get; set; }

    /// <summary>The date and time by when the merchant must respond to the dispute, in Internet date and time format. If the merchant does not respond by this date and time, the dispute is closed in the customer's favor. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("seller_response_due_date")]
    public string? SellerResponseDueDate { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<DisputeLinkDescription>? Links { get; set; }
}
