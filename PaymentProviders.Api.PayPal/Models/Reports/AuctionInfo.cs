using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The auction information.</summary>
public class AuctionInfo
{
    /// <summary>The name of the auction site.</summary>
    [JsonProperty("auction_site")]
    public string? AuctionSite { get; set; }

    /// <summary>The auction site URL.</summary>
    [JsonProperty("auction_item_site")]
    public string? AuctionItemSite { get; set; }

    /// <summary>The ID of the buyer who makes the purchase in the auction. This ID might be different from the payer ID provided for the payment.</summary>
    [JsonProperty("auction_buyer_id")]
    public string? AuctionBuyerId { get; set; }

    /// <summary>The date and time when the auction closes.</summary>
    [JsonProperty("auction_closing_date")]
    public string? AuctionClosingDate { get; set; }
}
