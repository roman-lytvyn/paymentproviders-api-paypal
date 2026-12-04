using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The shipping information.</summary>
public class ShippingInfo
{
    /// <summary>The recipient's name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The shipping method that is associated with this order.</summary>
    [JsonProperty("method")]
    public string? Method { get; set; }

    /// <summary>The shipping address that is associated with this order.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>The secondary shipping address that is associated with this order.</summary>
    [JsonProperty("secondary_shipping_address")]
    public Address? SecondaryShippingAddress { get; set; }
}
