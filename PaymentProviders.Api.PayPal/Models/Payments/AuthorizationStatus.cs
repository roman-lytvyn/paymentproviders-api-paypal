namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status for the authorized payment.</summary>
public static class AuthorizationStatus
{
    public const string Created = "CREATED";

    public const string Captured = "CAPTURED";

    public const string Denied = "DENIED";

    public const string PartiallyCaptured = "PARTIALLY_CAPTURED";

    public const string Voided = "VOIDED";

    public const string Pending = "PENDING";
}
