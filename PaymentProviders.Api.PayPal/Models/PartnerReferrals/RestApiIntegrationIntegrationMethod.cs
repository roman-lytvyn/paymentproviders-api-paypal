namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The REST-credential integration method.</summary>
public static class RestApiIntegrationIntegrationMethod
{
    /// <summary>Braintree integration method.</summary>
    public const string Braintree = "BRAINTREE";

    /// <summary>PayPal integration method.</summary>
    public const string Paypal = "PAYPAL";

    /// <summary>Indicates that merchant onboarding will be done via the Embedded SDK.</summary>
    public const string Sdk = "SDK";
}
