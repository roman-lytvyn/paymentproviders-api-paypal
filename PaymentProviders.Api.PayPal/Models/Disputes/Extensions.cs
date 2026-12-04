using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The extended properties for the dispute. Includes additional information for a dispute category, such as billing disputes, the original transaction ID, and the correct amount.</summary>
public class Extensions
{
    /// <summary>Indicates that the merchant was contacted.</summary>
    [JsonProperty("merchant_contacted")]
    public bool? MerchantContacted { get; set; }

    /// <summary>The outcome when the customer has contacted the merchant.</summary>
    /// <seealso cref="MerchantContactedOutcome"/>
    [JsonProperty("merchant_contacted_outcome")]
    public string? MerchantContactedOutcome { get; set; }

    /// <summary>The date and time when merchant was contacted.</summary>
    [JsonProperty("merchant_contacted_time")]
    public string? MerchantContactedTime { get; set; }

    /// <summary>The method used to contact the merchant.</summary>
    /// <seealso cref="MerchantContactedMode"/>
    [JsonProperty("merchant_contacted_mode")]
    public string? MerchantContactedMode { get; set; }

    /// <summary>The date and time when the buyer contacted the partner to file a dispute, in Internet date and time format. For example, *<c>yyyy</c>*-*<c>MM</c>*-*<c>dd</c>*<c>T</c>*<c>HH</c>*:*<c>mm</c>*:*<c>ss</c>*.*<c>SSS</c>*<c>Z</c>.</summary>
    [JsonProperty("buyer_contacted_time")]
    public string? BuyerContactedTime { get; set; }

    /// <summary>The channel through which the buyer contacted the partner to file a dispute. Partners that allow buyers to create dispute from multiple channels can use this field to help identify which channel was used for each individual dispute.</summary>
    [JsonProperty("buyer_contacted_channel")]
    public string? BuyerContactedChannel { get; set; }

    /// <summary>The billing issue details.</summary>
    [JsonProperty("billing_dispute_properties")]
    public BillingDisputesProperties? BillingDisputeProperties { get; set; }

    /// <summary>The customer-provided merchandise issue details for the dispute.</summary>
    [JsonProperty("merchandize_dispute_properties")]
    public MerchandizeDisputeProperties? MerchandizeDisputeProperties { get; set; }

    /// <summary>The dispute source through which customer initiated the dispute.</summary>
    /// <seealso cref="DisputeSource"/>
    [JsonProperty("reported_source")]
    public string? ReportedSource { get; set; }
}
