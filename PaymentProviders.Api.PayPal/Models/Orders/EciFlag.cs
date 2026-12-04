namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Electronic Commerce Indicator (ECI). The ECI value is part of the 2 data elements that indicate the transaction was processed electronically. This should be passed on the authorization transaction to the Gateway/Processor.</summary>
public static class EciFlag
{
    /// <summary>Mastercard non-3-D Secure transaction.</summary>
    public const string MastercardNon3dSecureTransaction = "MASTERCARD_NON_3D_SECURE_TRANSACTION";

    /// <summary>Mastercard attempted authentication transaction.</summary>
    public const string MastercardAttemptedAuthenticationTransaction = "MASTERCARD_ATTEMPTED_AUTHENTICATION_TRANSACTION";

    /// <summary>Mastercard fully authenticated transaction.</summary>
    public const string MastercardFullyAuthenticatedTransaction = "MASTERCARD_FULLY_AUTHENTICATED_TRANSACTION";

    /// <summary>VISA, AMEX, JCB, DINERS CLUB fully authenticated transaction.</summary>
    public const string FullyAuthenticatedTransaction = "FULLY_AUTHENTICATED_TRANSACTION";

    /// <summary>VISA, AMEX, JCB, DINERS CLUB attempted authentication transaction.</summary>
    public const string AttemptedAuthenticationTransaction = "ATTEMPTED_AUTHENTICATION_TRANSACTION";

    /// <summary>VISA, AMEX, JCB, DINERS CLUB non-3-D Secure transaction.</summary>
    public const string Non3dSecureTransaction = "NON_3D_SECURE_TRANSACTION";
}
