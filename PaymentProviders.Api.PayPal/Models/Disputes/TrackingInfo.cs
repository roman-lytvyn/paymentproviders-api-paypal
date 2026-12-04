using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tracking information.</summary>
public class TrackingInfo
{
    /// <summary>The name of the shipment carrier for the transaction for this dispute.</summary>
    /// <seealso cref="TrackingInfoCarrierName"/>
    [JsonProperty("carrier_name")]
    public string? CarrierName { get; set; }

    /// <summary>The name of carrier in free-form text for unavailable carriers. This field is mandatory when <c>carrier_name</c> is <c>OTHER</c>.</summary>
    [JsonProperty("carrier_name_other")]
    public string? CarrierNameOther { get; set; }

    /// <summary>The URL to track the dispute-related transaction shipment.</summary>
    [JsonProperty("tracking_url")]
    public string? TrackingUrl { get; set; }

    /// <summary>The number to track the dispute-related transaction shipment.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }
}
