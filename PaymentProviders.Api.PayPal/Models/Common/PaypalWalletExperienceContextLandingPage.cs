namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of landing page to show on the PayPal site for customer checkout.</summary>
public static class PaypalWalletExperienceContextLandingPage
{
    /// <summary>When the customer clicks PayPal Checkout, the customer is redirected to a page to log in to PayPal and approve the payment.</summary>
    public const string Login = "LOGIN";

    /// <summary>When the customer clicks PayPal Checkout, the customer is redirected to a page to enter credit or debit card and other relevant billing information required to complete the purchase. This option has previously been also called as 'BILLING'</summary>
    public const string GuestCheckout = "GUEST_CHECKOUT";

    /// <summary>When the customer clicks PayPal Checkout, the customer is redirected to either a page to log in to PayPal and approve the payment or to a page to enter credit or debit card and other relevant billing information required to complete the purchase, depending on their previous interaction with PayPal.</summary>
    public const string NoPreference = "NO_PREFERENCE";

    /// <summary>DEPRECATED - please use GUEST_CHECKOUT. All implementations of 'BILLING' will be routed to 'GUEST_CHECKOUT'. When the customer clicks PayPal Checkout, the customer is redirected to a page to enter credit or debit card and other relevant billing information required to complete the purchase.</summary>
    public const string Billing = "BILLING";
}
