namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Status of the payment resource.</summary>
public static class PaymentResourceDetailedResponseStatus
{
    /// <summary>The payment resource is active.</summary>
    public const string Active = "ACTIVE";

    /// <summary>The payment resource is inactive.</summary>
    public const string Inactive = "INACTIVE";
}
