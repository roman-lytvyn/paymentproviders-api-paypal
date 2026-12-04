namespace PaymentProviders.Api.PayPal.Models;

/// <summary>This field specifies the payment flow, expected to provide a hint about which payment action the customer is intending to perform.</summary>
public static class FindEligibleMethodsRequestPreferencesPaymentFlow
{
    public const string OneTimePayment = "ONE_TIME_PAYMENT";

    public const string RecurringPayment = "RECURRING_PAYMENT";

    public const string VaultWithPayment = "VAULT_WITH_PAYMENT";

    public const string VaultWithoutPayment = "VAULT_WITHOUT_PAYMENT";
}
