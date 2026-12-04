namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Set of unique payment methods.</summary>
public static class FindEligibleMethodsRequestPreferencesPaymentSourceConstraintPaymentSources
{
    public const string Paypal = "PAYPAL";

    public const string Venmo = "VENMO";

    public const string PaypalCredit = "PAYPAL_CREDIT";

    public const string PaypalPayLater = "PAYPAL_PAY_LATER";
}
