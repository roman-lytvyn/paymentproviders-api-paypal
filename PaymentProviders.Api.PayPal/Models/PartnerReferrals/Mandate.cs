using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Seller’s consent to operate on this financial instrument.</summary>
public class Mandate
{
    /// <summary>Whether mandate was accepted or not.</summary>
    [JsonProperty("accepted")]
    public bool? Accepted { get; set; }
}
