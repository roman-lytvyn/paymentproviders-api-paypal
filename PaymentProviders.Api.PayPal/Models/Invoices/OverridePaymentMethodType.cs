namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment method types that can be configured in the payment method overrides object for invoice payments. Note: To use <c>PAY_BY_BANK</c>, you must first complete the onboarding process. Visit the onboarding page to get started. Once onboarding is complete, you can configure <c>PAY_BY_BANK</c> as a payment method.</summary>
public static class OverridePaymentMethodType
{
    /// <summary>Enables the buyer to pay the invoice directly from their bank account. Available only for US-based merchants and invoices with USD currency.</summary>
    public const string PayByBank = "PAY_BY_BANK";

    /// <summary>Enables the buyer to pay the invoice via ACH bank transfer.</summary>
    public const string Ach = "ACH";
}
