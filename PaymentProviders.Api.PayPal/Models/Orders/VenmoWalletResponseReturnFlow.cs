namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Merchant preference on how the buyer can navigate back to merchant website post approving the transaction on the Venmo App.</summary>
public static class VenmoWalletResponseReturnFlow
{
    /// <summary>After payment approval in the PayPal App, buyer will automatically be redirected to the merchant website.</summary>
    public const string Auto = "AUTO";

    /// <summary>After payment approval in the PayPal App, buyer will be asked to manually navigate back to the merchant website where they started the transaction from. The buyer is shown a message like 'Return to Merchant' to return to the source where the transaction actually started.</summary>
    public const string Manual = "MANUAL";
}
