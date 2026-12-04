namespace PaymentProviders.Api.PayPal.Models;

/// <summary>DEPRECATED. DEPRECATED. The type of landing page to show on the PayPal site for customer checkout. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.landing_page</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object. DEPRECATED See Since Version payment_source.paypal.experience_context.landing_page 2.9</summary>
public static class OrderApplicationContextLandingPage
{
    /// <summary>When the customer clicks PayPal Checkout, the customer is redirected to a page to log in to PayPal and approve the payment.</summary>
    public const string Login = "LOGIN";

    /// <summary>When the customer clicks PayPal Checkout, the customer is redirected to a page to enter credit or debit card and other relevant billing information required to complete the purchase.</summary>
    public const string Billing = "BILLING";

    /// <summary>When the customer clicks PayPal Checkout, the customer is redirected to either a page to log in to PayPal and approve the payment or to a page to enter credit or debit card and other relevant billing information required to complete the purchase, depending on their previous interaction with PayPal.</summary>
    public const string NoPreference = "NO_PREFERENCE";
}
