namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the item shipment.</summary>
public static class TrackerStatus
{
    /// <summary>The shipment was cancelled and the tracking number no longer applies.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>The merchant has assigned a tracking number to the items being shipped from the Order. This does not correspond to the carrier's actual status for the shipment. The latest status of the parcel must be retrieved from the carrier.</summary>
    public const string Shipped = "SHIPPED";
}
