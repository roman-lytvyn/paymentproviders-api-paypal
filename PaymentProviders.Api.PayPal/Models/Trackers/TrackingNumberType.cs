namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tracking number type.</summary>
public static class TrackingNumberType
{
    /// <summary>A merchant-provided tracking number.</summary>
    public const string CarrierProvided = "CARRIER_PROVIDED";

    /// <summary>A marketplace-provided tracking number.</summary>
    public const string E2ePartnerProvided = "E2E_PARTNER_PROVIDED";
}
