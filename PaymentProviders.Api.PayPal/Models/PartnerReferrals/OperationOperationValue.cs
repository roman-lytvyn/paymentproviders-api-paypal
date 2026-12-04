namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The operation to enable for the customer. To enable the collection of the API permissions that you require to integrate with the customer, specify <c>API_INTEGRATION</c>. <c>BANK_ADDITION</c> is supported only for the US.</summary>
public static class OperationOperationValue
{
    /// <summary>The operation used by partner request permission for customers api access.</summary>
    public const string ApiIntegration = "API_INTEGRATION";

    /// <summary>Captured state of an order.</summary>
    public const string BankAddition = "BANK_ADDITION";

    /// <summary>The operation to create a billing agreement.</summary>
    public const string BillingAgreement = "BILLING_AGREEMENT";

    /// <summary>The operation to create a contextual marketing consent.</summary>
    public const string ContextualMarketingConsent = "CONTEXTUAL_MARKETING_CONSENT";

    /// <summary>The operation to create merchant account using referral data without UIs.</summary>
    public const string OfflineOnboarding = "OFFLINE_ONBOARDING";

    /// <summary>The operation to be used to distinguish traffic coming from Salesforce.</summary>
    public const string SalesforceReferral = "SALESFORCE_REFERRAL";
}
