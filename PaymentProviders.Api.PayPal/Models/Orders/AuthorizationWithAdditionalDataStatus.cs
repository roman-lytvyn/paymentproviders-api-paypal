namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status for the authorized payment.</summary>
public static class AuthorizationWithAdditionalDataStatus
{
    /// <summary>The authorized payment is created. No captured payments have been made for this authorized payment.</summary>
    public const string Created = "CREATED";

    /// <summary>The authorized payment has one or more captures against it. The sum of these captured payments is greater than the amount of the original authorized payment.</summary>
    public const string Captured = "CAPTURED";

    /// <summary>PayPal cannot authorize funds for this authorized payment.</summary>
    public const string Denied = "DENIED";

    /// <summary>A captured payment was made for the authorized payment for an amount that is less than the amount of the original authorized payment.</summary>
    public const string PartiallyCaptured = "PARTIALLY_CAPTURED";

    /// <summary>The authorized payment was voided. No more captured payments can be made against this authorized payment.</summary>
    public const string Voided = "VOIDED";

    /// <summary>The created authorization is in pending state. For more information, see <c>status.details</c>.</summary>
    public const string Pending = "PENDING";
}
