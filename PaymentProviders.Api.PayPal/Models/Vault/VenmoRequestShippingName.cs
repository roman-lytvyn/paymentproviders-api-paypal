using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The name of the party.</summary>
public class VenmoRequestShippingName
{
    /// <summary>When the party is a person, the party's full name.</summary>
    [JsonProperty("full_name")]
    public string? FullName { get; set; }
}
