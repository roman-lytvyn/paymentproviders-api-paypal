namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of landing page to display on the PayPal site for user checkout. To use the non-PayPal account landing page, set to <c>Billing</c>. To use the PayPal account login landing page, set to <c>Login</c>.</summary>
public static class FlowConfigLandingPageType
{
    /// <summary>login</summary>
    public const string Login = "login";

    /// <summary>billing</summary>
    public const string Billing = "billing";
}
