namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the item shipment. For allowed values, see Shipping Statuses.</summary>
public static class TrackingStatus
{
    /// <summary>The shipment was cancelled and the tracking number no longer applies.</summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>The item was already delivered when the tracking number was uploaded.</summary>
    public const string Delivered = "DELIVERED";

    /// <summary>Either the buyer physically picked up the item or the seller delivered the item in person without involving any couriers or postal companies.</summary>
    public const string LocalPickup = "LOCAL_PICKUP";

    /// <summary>The item is on hold. Its shipment was temporarily stopped due to bad weather, a strike, customs, or another reason.</summary>
    public const string OnHold = "ON_HOLD";

    /// <summary>The item was shipped and is on the way.</summary>
    public const string Shipped = "SHIPPED";

    /// <summary>The shipment was created.</summary>
    public const string ShipmentCreated = "SHIPMENT_CREATED";

    /// <summary>The shipment was dropped off.</summary>
    public const string DroppedOff = "DROPPED_OFF";

    /// <summary>The shipment is in transit on its way to the buyer.</summary>
    public const string InTransit = "IN_TRANSIT";

    /// <summary>The shipment was returned.</summary>
    public const string Returned = "RETURNED";

    /// <summary>The label was printed for the shipment.</summary>
    public const string LabelPrinted = "LABEL_PRINTED";

    /// <summary>An error occurred with the shipment.</summary>
    public const string Error = "ERROR";

    /// <summary>The shipment is unconfirmed.</summary>
    public const string Unconfirmed = "UNCONFIRMED";

    /// <summary>Pick-up failed for the shipment.</summary>
    public const string PickupFailed = "PICKUP_FAILED";

    /// <summary>The delivery was delayed for the shipment.</summary>
    public const string DeliveryDelayed = "DELIVERY_DELAYED";

    /// <summary>The delivery was scheduled for the shipment.</summary>
    public const string DeliveryScheduled = "DELIVERY_SCHEDULED";

    /// <summary>The delivery failed for the shipment.</summary>
    public const string DeliveryFailed = "DELIVERY_FAILED";

    /// <summary>The shipment is being returned.</summary>
    public const string Inreturn = "INRETURN";

    /// <summary>The shipment is in process.</summary>
    public const string InProcess = "IN_PROCESS";

    /// <summary>The shipment is new.</summary>
    public const string New = "NEW";

    /// <summary>If the shipment is cancelled for any reason, its state is void.</summary>
    public const string Void = "VOID";

    /// <summary>The shipment was processed.</summary>
    public const string Processed = "PROCESSED";

    /// <summary>The shipment was not shipped.</summary>
    public const string NotShipped = "NOT_SHIPPED";

    /// <summary>Virtual product or service was completed.</summary>
    public const string Completed = "COMPLETED";
}
