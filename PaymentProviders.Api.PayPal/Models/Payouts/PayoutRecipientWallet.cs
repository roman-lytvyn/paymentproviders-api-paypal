namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The wallet where the recipient receives the payout. Payouts to Venmo recipients require a 'note' string and a US mobile phone number.</summary>
public static class PayoutRecipientWallet
{
    /// <summary>PayPal Wallet.</summary>
    public const string Paypal = "PAYPAL";

    /// <summary>Venmo Wallet.</summary>
    public const string Venmo = "VENMO";
}
