using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The information for a purchased item in a disputed transaction.</summary>
public class ItemInfo
{
    /// <summary>The item ID. If the merchant provides multiple pieces of evidence and the transaction has multiple item IDs, the merchant can use this value to associate a piece of evidence with an item ID.</summary>
    [JsonProperty("item_id")]
    public string? ItemId { get; set; }

    /// <summary>The item name.</summary>
    [JsonProperty("item_name")]
    public string? ItemName { get; set; }

    /// <summary>The item description.</summary>
    [JsonProperty("item_description")]
    public string? ItemDescription { get; set; }

    /// <summary>The count of the item in the dispute. Must be a whole number.</summary>
    [JsonProperty("item_quantity")]
    public string? ItemQuantity { get; set; }

    /// <summary>The ID of the transaction in the partner system. The partner transaction ID is returned at an item level because the partner might show different transactions for different items in the cart.</summary>
    [JsonProperty("partner_transaction_id")]
    public string? PartnerTransactionId { get; set; }

    /// <summary>The reason for the item-level dispute. For information about the required information for each dispute reason and associated evidence type, see dispute reasons.</summary>
    /// <seealso cref="DisputeReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>The amount of the item in the dispute.</summary>
    [JsonProperty("dispute_amount")]
    public Money? DisputeAmount { get; set; }

    /// <summary>Any notes provided with the item.</summary>
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    /// <summary>The type of the item which has the issue.</summary>
    /// <seealso cref="ItemType"/>
    [JsonProperty("item_type")]
    public string? ItemType { get; set; }

    [JsonProperty("product_details")]
    public dynamic? ProductDetails { get; set; }

    [JsonProperty("service_details")]
    public dynamic? ServiceDetails { get; set; }

    [JsonProperty("booking_details")]
    public dynamic? BookingDetails { get; set; }

    [JsonProperty("digital_download_details")]
    public dynamic? DigitalDownloadDetails { get; set; }

    [JsonProperty("cancellation_details")]
    public dynamic? CancellationDetails { get; set; }

    [JsonProperty("agreed_refund_details")]
    public dynamic? AgreedRefundDetails { get; set; }
}
