namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The merchant-preferred payment methods.</summary>
public static class PaypalWalletExperienceContextPaymentMethodPreference
{
    /// <summary>Accepts any type of payment from the customer.</summary>
    public const string Unrestricted = "UNRESTRICTED";

    /// <summary>Accepts only immediate payment from the customer. For example, credit card, PayPal balance, or instant ACH. Ensures that at the time of capture, the payment does not have the <c>pending</c> status.</summary>
    public const string ImmediatePaymentRequired = "IMMEDIATE_PAYMENT_REQUIRED";
}
