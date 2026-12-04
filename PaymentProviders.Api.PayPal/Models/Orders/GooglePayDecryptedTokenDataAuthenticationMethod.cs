namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Authentication Method which is used for the card transaction.</summary>
public static class GooglePayDecryptedTokenDataAuthenticationMethod
{
    /// <summary>This authentication method is associated with payment cards stored on file with the user's Google Account. Returned payment data includes primary account number (PAN) with the expiration month and the expiration year.</summary>
    public const string PanOnly = "PAN_ONLY";

    /// <summary>Returned payment data includes a 3-D Secure (3DS) cryptogram generated on the device. -&gt; If authentication_method=CRYPTOGRAM, it is required that 'cryptogram' parameter in the request has a valid 3-D Secure (3DS) cryptogram generated on the device.</summary>
    public const string Cryptogram3ds = "CRYPTOGRAM_3DS";
}
