using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The dispute details.</summary>
public class Dispute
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

    /// <summary>An array of transactions for which disputes were created.</summary>
    [JsonProperty("disputed_transactions")]
    public List<TransactionInfo>? DisputedTransactions { get; set; }

    /// <summary>The reason for the item-level dispute. For information about the required information for each dispute reason and associated evidence type, see dispute reasons.</summary>
    /// <seealso cref="DisputeReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The overall status of the dispute, constant for all the parties involved at anytime during the dispute lifecycle.</summary>
    /// <seealso cref="DisputeStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The amount in the transaction that the customer originally disputed. Because customers can sometimes dispute only part of the payment, the disputed amount might be different from the total gross or net amount of the original transaction.</summary>
    [JsonProperty("dispute_amount")]
    public Money? DisputeAmount { get; set; }

    /// <summary>The asset in the transaction that the customer disputed.</summary>
    [JsonProperty("dispute_asset")]
    public Cryptocurrency? DisputeAsset { get; set; }

    /// <summary>Policy that determines whether the fee needs to be charged, retained or returned while moving the money as part of dispute process.</summary>
    [JsonProperty("fee_policy")]
    public Dictionary<string, dynamic>? FeePolicy { get; set; }

    /// <summary>The code that identifies the reason for the credit card chargeback. Each card issuer follows their own standards for defining reason type, code, and its format. For more details about the external reason code, see the card issue site. Available for only unbranded transactions.</summary>
    [JsonProperty("external_reason_code")]
    public string? ExternalReasonCode { get; set; }

    /// <summary>The outcome of a dispute.</summary>
    [JsonProperty("dispute_outcome")]
    public DisputeOutcome? DisputeOutcome { get; set; }

    /// <summary>The Teammate Adjudication details for the dispute.</summary>
    [JsonProperty("adjudications")]
    public List<Adjudication>? Adjudications { get; set; }

    /// <summary>DEPRECATED The Money movement details for the dispute.</summary>
    [JsonProperty("money_movements")]
    public List<MoneyMovement>? MoneyMovements { get; set; }

    /// <summary>The movements of fund due to the dispute.</summary>
    [JsonProperty("fund_movements")]
    public List<FundMovement>? FundMovements { get; set; }

    /// <summary>The stage in the dispute lifecycle.</summary>
    /// <seealso cref="DisputeLifecycleStage"/>
    [JsonProperty("dispute_life_cycle_stage")]
    public string? DisputeLifeCycleStage { get; set; }

    /// <summary>The channel where the customer created the dispute.</summary>
    /// <seealso cref="DisputeChannel"/>
    [JsonProperty("dispute_channel")]
    public string? DisputeChannel { get; set; }

    /// <summary>An array of customer- or merchant-posted messages for the dispute.</summary>
    [JsonProperty("messages")]
    public List<Message>? Messages { get; set; }

    /// <summary>The extended properties for the dispute. Includes additional information for a dispute category, such as billing disputes, the original transaction ID, and the correct amount.</summary>
    [JsonProperty("extensions")]
    public Extensions? Extensions { get; set; }

    /// <summary>An array of evidence documents.</summary>
    [JsonProperty("evidences")]
    public List<Evidence>? Evidences { get; set; }

    /// <summary>The date and time by when the customer must respond to the dispute, in Internet date and time format. If the customer does not respond by this date and time, the dispute is closed in the merchant's favor. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("buyer_response_due_date")]
    public string? BuyerResponseDueDate { get; set; }

    /// <summary>The date and time by when the merchant must respond to the dispute, in Internet date and time format. If the merchant does not respond by this date and time, the dispute is closed in the customer's favor. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("seller_response_due_date")]
    public string? SellerResponseDueDate { get; set; }

    /// <summary>The merchant-proposed offer for a dispute.</summary>
    [JsonProperty("offer")]
    public Offer? Offer { get; set; }

    /// <summary>The refund details.</summary>
    [JsonProperty("refund_details")]
    public RefundDetails? RefundDetails { get; set; }

    /// <summary>The contact details that a merchant provides to the customer to use to share their evidence documents.</summary>
    [JsonProperty("communication_details")]
    public CommunicationDetails? CommunicationDetails { get; set; }

    /// <summary>An array of all the supporting information that are associated to this dispute.</summary>
    [JsonProperty("supporting_info")]
    public List<SupportingInfo>? SupportingInfo { get; set; }

    /// <summary>The allowed response options for the buyer/seller update actions.</summary>
    [JsonProperty("allowed_response_options")]
    public AllowedResponseOptions? AllowedResponseOptions { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<DisputeLinkDescription>? Links { get; set; }
}
