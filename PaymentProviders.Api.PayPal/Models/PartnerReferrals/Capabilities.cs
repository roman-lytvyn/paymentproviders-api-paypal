namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional capabilities of the selected PayPal product for which the customer is being onboarded.</summary>
public static class Capabilities
{
    /// <summary>Enables capability to save payment methods. Supported only when ADVANCED_VAULTING is requested and EXPRESS_CHECKOUT or PPCP is also requested.</summary>
    public const string PaypalWalletVaultingAdvanced = "PAYPAL_WALLET_VAULTING_ADVANCED";

    /// <summary>Enables Pay Upon Invoice (PUI) which is a deferred payment method that allows a buyer to buy now and pay later. Supported only when PAYMENT_METHODS is requested.</summary>
    public const string PayUponInvoice = "PAY_UPON_INVOICE";

    /// <summary>Enables Apple Pay capability. Supported only when PAYMENT_METHODS is requested.</summary>
    public const string ApplePay = "APPLE_PAY";

    /// <summary>Enables Google Pay capability. Supported only when PAYMENT_METHODS is requested.</summary>
    public const string GooglePay = "GOOGLE_PAY";
}
