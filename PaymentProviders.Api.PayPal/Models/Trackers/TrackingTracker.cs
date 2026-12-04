using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tracking information for a shipment.</summary>
public class TrackingTracker
{
    /// <summary>The PayPal transaction ID.</summary>
    [JsonProperty("transaction_id")]
    public string? TransactionId { get; set; }

    /// <summary>The tracking number for the shipment. This property supports only ASCII characters and does not allow URL, phone number, or email formats. Carrier information (<c>carrier</c>) is required if a tracking number is provided.</summary>
    [JsonProperty("tracking_number")]
    public string? TrackingNumber { get; set; }

    /// <summary>The type of tracking number.</summary>
    /// <seealso cref="TrackingNumberType"/>
    [JsonProperty("tracking_number_type")]
    public string? TrackingNumberType { get; set; }

    /// <summary>The status of the item shipment. For allowed values, see Shipping Statuses.</summary>
    /// <seealso cref="TrackingStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The date when the shipment occurred, in Internet date and time format.</summary>
    [JsonProperty("shipment_date")]
    public string? ShipmentDate { get; set; }

    /// <summary>The carrier for the shipment. Carrier information is required when tracking_number is provided. Some carriers have a global version as well as local subsidiaries. The subsidiaries are repeated over many countries and might also have an entry in the global list. Choose the carrier for your country. If the carrier is not available for your country, choose the global version of the carrier. If your carrier name is not in the list, set <c>carrier</c> to <c>OTHER</c> and set carrier name in <c>carrier_name_other</c>. For allowed values, see Carriers.</summary>
    [JsonProperty("carrier")]
    public string? Carrier { get; set; }

    /// <summary>The name of the carrier for the shipment. Provide this value only if the carrier parameter is OTHER.</summary>
    [JsonProperty("carrier_name_other")]
    public string? CarrierNameOther { get; set; }

    /// <summary>The postage payment ID.</summary>
    [JsonProperty("postage_payment_id")]
    public string? PostagePaymentId { get; set; }

    /// <summary>If true , sends an email notification to the buyer of the PayPal transaction. The email contains the tracking information that was uploaded through the API.</summary>
    [JsonProperty("notify_buyer")]
    public bool? NotifyBuyer { get; set; }

    /// <summary>The quantity of items shipped.</summary>
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    /// <summary>Indicates whether the carrier validated the tracking number.</summary>
    [JsonProperty("tracking_number_validated")]
    public bool? TrackingNumberValidated { get; set; }

    /// <summary>The date and time when the tracking information was last updated, in Internet date and time format.</summary>
    [JsonProperty("last_updated_time")]
    public string? LastUpdatedTime { get; set; }

    /// <summary>To denote whether the shipment is sent forward to the receiver or returned back.</summary>
    /// <seealso cref="TrackingTrackerShipmentDirection"/>
    [JsonProperty("shipment_direction")]
    public string? ShipmentDirection { get; set; }

    /// <summary>To denote which party uploaded the shipment tracking info.</summary>
    /// <seealso cref="TrackingTrackerShipmentUploader"/>
    [JsonProperty("shipment_uploader")]
    public string? ShipmentUploader { get; set; }

    /// <summary>Encrypted PayPal Account ID of the buyer or seller.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>Tracking Link of the shipment.</summary>
    [JsonProperty("tracking_url")]
    public string? TrackingUrl { get; set; }

    /// <summary>Indicates the fulfillment service used to deliver an order.</summary>
    [JsonProperty("fulfillment_provider")]
    public string? FulfillmentProvider { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
