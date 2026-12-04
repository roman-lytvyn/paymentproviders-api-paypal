namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates the type of payment data passed, in case of Non China the payment data is 3DSECURE and for China it is EMV.</summary>
public static class ApplePayDecryptedTokenDataPaymentDataType
{
    /// <summary>The card was authenticated using 3D Secure (3DS) authentication scheme. While using this value make sure to populate cryptogram and eci_indicator as part of payment data..</summary>
    public const string _3dsecure = "3DSECURE";

    /// <summary>The card was authenticated using EMV method, which is applicable for China. While using this value make sure to pass emv_data and pin as part of payment data.</summary>
    public const string Emv = "EMV";
}
