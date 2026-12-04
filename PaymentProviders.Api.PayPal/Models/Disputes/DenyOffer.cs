using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A customer request to deny the offer made by the merchant.</summary>
public class DenyOffer
{
    /// <summary>The customer notes about the denial of offer. PayPal can but the merchant cannot view these notes.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }
}
