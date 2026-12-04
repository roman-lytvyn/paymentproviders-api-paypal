using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The required operation to share data.</summary>
public class Operation
{
    /// <summary>The operation to enable for the customer. To enable the collection of the API permissions that you require to integrate with the customer, specify <c>API_INTEGRATION</c>. <c>BANK_ADDITION</c> is supported only for the US.</summary>
    /// <seealso cref="OperationOperationValue"/>
    [JsonProperty("operation")]
    public string? OperationValue { get; set; }

    /// <summary>The integration details for the partner and customer relationship. Required if <c>operation</c> is <c>API_INTEGRATION</c>.</summary>
    [JsonProperty("api_integration_preference")]
    public IntegrationDetails? ApiIntegrationPreference { get; set; }

    /// <summary>The preference details for offline onboarding without UI.</summary>
    [JsonProperty("offline_onboarding_preference")]
    public Dictionary<string, object>? OfflineOnboardingPreference { get; set; }

    /// <summary>The details of the billing agreement between the partner and a seller.</summary>
    [JsonProperty("billing_agreement")]
    public BillingAgreement? BillingAgreement { get; set; }
}
