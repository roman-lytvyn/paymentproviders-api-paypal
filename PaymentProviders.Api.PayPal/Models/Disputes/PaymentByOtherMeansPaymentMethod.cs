namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment method.</summary>
public static class PaymentByOtherMeansPaymentMethod
{
    /// <summary>The payment method was cash.</summary>
    public const string Cash = "CASH";

    /// <summary>The payment method was a credit card.</summary>
    public const string CreditCard = "CREDIT_CARD";

    /// <summary>The payment method was a check.</summary>
    public const string Check = "CHECK";

    /// <summary>The payment method was PayPal.</summary>
    public const string Paypal = "PAYPAL";

    /// <summary>The payment method was a debit card.</summary>
    public const string DebitCard = "DEBIT_CARD";

    /// <summary>The payment method was a gift card.</summary>
    public const string GiftCard = "GIFT_CARD";

    /// <summary>The payment method was through bank transfer.</summary>
    public const string BankTransfer = "BANK_TRANSFER";
}
