namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The item category type.</summary>
public static class ItemRequestCategory
{
    /// <summary>Goods that are stored, delivered, and used in their electronic format. This value is not currently supported for API callers that leverage the PayPal for Commerce Platform product.</summary>
    public const string DigitalGoods = "DIGITAL_GOODS";

    /// <summary>A tangible item that can be shipped with proof of delivery.</summary>
    public const string PhysicalGoods = "PHYSICAL_GOODS";

    /// <summary>A contribution or gift for which no good or service is exchanged, usually to a not for profit organization.</summary>
    public const string Donation = "DONATION";
}
