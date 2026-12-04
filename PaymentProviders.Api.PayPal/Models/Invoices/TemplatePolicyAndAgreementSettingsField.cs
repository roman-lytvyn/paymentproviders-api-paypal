namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The field names for the policy and agreement details in the template.</summary>
public static class TemplatePolicyAndAgreementSettingsField
{
    /// <summary>Cancellation policy information in the invoice template.</summary>
    public const string CancellationPolicy = "CANCELLATION_POLICY";

    /// <summary>Payment terms information in the invoice template.</summary>
    public const string PaymentTerms = "PAYMENT_TERMS";

    /// <summary>Return policy information in the invoice template.</summary>
    public const string ReturnPolicy = "RETURN_POLICY";

    /// <summary>Service agreement information in the invoice template.</summary>
    public const string ServiceAgreement = "SERVICE_AGREEMENT";

    /// <summary>Terms and conditions information in the invoice template.</summary>
    public const string TermsAndConditions = "TERMS_AND_CONDITIONS";
}
