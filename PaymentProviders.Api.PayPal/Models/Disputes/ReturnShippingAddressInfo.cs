using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Merchant provided information regarding return shipping address.</summary>
public class ReturnShippingAddressInfo
{
    /// <summary>The merchant's preference to save the return shipping address to their account profile.</summary>
    [JsonProperty("save_to_profile")]
    public bool? SaveToProfile { get; set; }

    /// <summary>The return address for the item. Required when the customer must return an item to the merchant for the <c>MERCHANDISE_OR_SERVICE_NOT_AS_DESCRIBED</c> dispute reason, especially if the refund amount is less than the dispute amount.</summary>
    [JsonProperty("address")]
    public DisputeAddressPortable? Address { get; set; }
}
