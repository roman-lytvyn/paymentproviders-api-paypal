namespace PaymentProviders.Api.PayPal.Models;

/// <summary>To denote whether the shipment is sent forward to the receiver or returned back.</summary>
public static class TrackingTrackerShipmentDirection
{
    /// <summary>The shipment is sent forward to the receiver.</summary>
    public const string Forward = "FORWARD";

    /// <summary>The shipment was returned back.</summary>
    public const string Return = "RETURN";
}
