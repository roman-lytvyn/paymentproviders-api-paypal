using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A customer request to accept the offer made by the merchant.</summary>
public class AcceptOffer
{
    /// <summary>The customer notes about accepting of offer. PayPal can but the merchant cannot view these notes.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }
}
