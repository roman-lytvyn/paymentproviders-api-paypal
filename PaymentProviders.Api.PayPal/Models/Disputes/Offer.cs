using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The merchant-proposed offer for a dispute.</summary>
public class Offer
{
    /// <summary>The customer-requested refund for this dispute.</summary>
    [JsonProperty("buyer_requested_amount")]
    public Money? BuyerRequestedAmount { get; set; }

    /// <summary>The merchant-offered refund for this dispute.</summary>
    [JsonProperty("seller_offered_amount")]
    public Money? SellerOfferedAmount { get; set; }

    /// <summary>The merchant-proposed offer type for the dispute.</summary>
    /// <seealso cref="OfferType"/>
    [JsonProperty("offer_type")]
    public string? OfferType { get; set; }

    /// <summary>An array of history information for an offer.</summary>
    [JsonProperty("history")]
    public List<OfferHistory>? History { get; set; }
}
