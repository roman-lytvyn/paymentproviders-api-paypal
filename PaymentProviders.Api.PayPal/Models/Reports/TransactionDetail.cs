using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The transaction details.</summary>
public class TransactionDetail
{
    /// <summary>The transaction information.</summary>
    [JsonProperty("transaction_info")]
    public ReportTransactionInfo? TransactionInfo { get; set; }

    /// <summary>The payer information.</summary>
    [JsonProperty("payer_info")]
    public PayerInfo? PayerInfo { get; set; }

    /// <summary>The shipping information.</summary>
    [JsonProperty("shipping_info")]
    public ShippingInfo? ShippingInfo { get; set; }

    /// <summary>The cart information.</summary>
    [JsonProperty("cart_info")]
    public CartInfo? CartInfo { get; set; }

    /// <summary>The store information.</summary>
    [JsonProperty("store_info")]
    public StoreInfo? StoreInfo { get; set; }

    /// <summary>The auction information.</summary>
    [JsonProperty("auction_info")]
    public AuctionInfo? AuctionInfo { get; set; }

    /// <summary>The incentive information.</summary>
    [JsonProperty("incentive_info")]
    public IncentiveInfo? IncentiveInfo { get; set; }
}
