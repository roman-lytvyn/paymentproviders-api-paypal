using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The allowed response options for the buyer/seller update actions.</summary>
public class AllowedResponseOptions
{
    /// <summary>The allowed response options when the seller acknowledges that the buyer has returned an item for the dispute.</summary>
    [JsonProperty("acknowledge_return_item")]
    public AcknowledgeReturnItemResponseOptions? AcknowledgeReturnItem { get; set; }

    /// <summary>The allowed response options when the merchant is accepting the claim.</summary>
    [JsonProperty("accept_claim")]
    public AcceptClaimResponseOptions? AcceptClaim { get; set; }

    /// <summary>The allowed response options when the merchant makes offer to the customer.</summary>
    [JsonProperty("make_offer")]
    public MakeOfferResponseOptions? MakeOffer { get; set; }
}
