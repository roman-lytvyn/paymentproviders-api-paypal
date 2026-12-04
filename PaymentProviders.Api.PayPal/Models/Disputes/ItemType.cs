namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of the item which has the issue.</summary>
public static class ItemType
{
    /// <summary>The product has an issue.</summary>
    public const string Product = "PRODUCT";

    /// <summary>The service has an issue.</summary>
    public const string Service = "SERVICE";

    /// <summary>The booking has an issue.</summary>
    public const string Booking = "BOOKING";

    /// <summary>The digital download has an issue.</summary>
    public const string DigitalDownload = "DIGITAL_DOWNLOAD";
}
