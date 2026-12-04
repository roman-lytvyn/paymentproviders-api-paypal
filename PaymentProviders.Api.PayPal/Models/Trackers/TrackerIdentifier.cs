using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tracking identifiers for a shipment.</summary>
public class TrackerIdentifier
{
    /// <summary>The PayPal transaction ID.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>The tracking number for the shipment.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
