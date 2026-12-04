namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of REST-endpoint integration. To integrate with Braintree v.zero for PayPal REST endpoints, specify <c>third_party_details</c>.</summary>
public static class RestApiIntegrationIntegrationType
{
    /// <summary>A first-party integration.</summary>
    public const string FirstParty = "FIRST_PARTY";

    /// <summary>A third-party integration.</summary>
    public const string ThirdParty = "THIRD_PARTY";
}
