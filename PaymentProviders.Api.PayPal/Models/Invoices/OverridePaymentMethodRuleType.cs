namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of rule that can be applied to a payment method configured via payment method overrides object on an invoice. Each rule controls how a payment method behaves based on the invoice total. System-defined threshold limits by payment method: PAY_BY_BANK - $1000</summary>
public static class OverridePaymentMethodRuleType
{
    /// <summary>When the invoice total exceeds the system-defined threshold, this rule restricts the invoice to accept only the specified payment method and disables all other payment methods. This rule is currently compatible only with the PAY_BY_BANK payment method.</summary>
    public const string ExclusiveAboveAmountThreshold = "EXCLUSIVE_ABOVE_AMOUNT_THRESHOLD";

    /// <summary>Restricts the invoice to accept payment only via ACH bank transfer and disables all other payment methods.</summary>
    public const string AllowOnlyAch = "ALLOW_ONLY_ACH";
}
