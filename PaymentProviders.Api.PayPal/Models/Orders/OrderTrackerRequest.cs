using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tracking details of an order.</summary>
public class OrderTrackerRequest
{
    /// <summary>The tracking number for the shipment. This property supports Unicode.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>The carrier for the shipment. Some carriers have a global version as well as local subsidiaries. The subsidiaries are repeated over many countries and might also have an entry in the global list. Choose the carrier for your country. If the carrier is not available for your country, choose the global version of the carrier. If your carrier name is not in the list, set <c>carrier</c> to <c>OTHER</c> and set carrier name in <c>carrier_name_other</c>. For allowed values, see Carriers.</summary>
    /// <seealso cref="ShipmentCarrier"/>
    [JsonProperty("carrier")]
    public string? Carrier { get; set; }

    /// <summary>The name of the carrier for the shipment. Provide this value only if the carrier parameter is OTHER. This property supports Unicode.</summary>
    [JsonProperty("carrier_name_other")]
    public string? CarrierNameOther { get; set; }

    /// <summary>The PayPal capture ID.</summary>
    [JsonProperty("capture_id")]
    public string? CaptureId { get; set; }

    /// <summary>If true, PayPal will send an email notification to the payer of the PayPal transaction. The email contains the tracking details provided through the Orders tracking API request. Independent of any value passed for <c>notify_payer</c>, the payer may receive tracking notifications within the PayPal app, based on the user's notification preferences.</summary>
    [JsonProperty("notify_payer")]
    public bool? NotifyPayer { get; set; }

    /// <summary>An array of details of items in the shipment.</summary>
    [JsonProperty("items")]
    public List<TrackerItem>? Items { get; set; }
}
