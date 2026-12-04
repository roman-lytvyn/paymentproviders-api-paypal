namespace PaymentProviders.Api.PayPal.Models;

/// <summary>To denote which party uploaded the shipment tracking info.</summary>
public static class TrackingTrackerShipmentUploader
{
    /// <summary>The tracking info uploader is the merchant selling the goods and shipping it to the buyer or the payment receiver of the transaction.</summary>
    public const string Merchant = "MERCHANT";

    /// <summary>The tracking info uploader is the consumer receiving the goods that was shipped by the merchant or the payment sender of the transaction.</summary>
    public const string Consumer = "CONSUMER";

    /// <summary>The tracking info uploader is the partner or marketplace or shipment facilitator who is uploading the tracking info on behalf of the merchant or consumer.</summary>
    public const string Partner = "PARTNER";
}
