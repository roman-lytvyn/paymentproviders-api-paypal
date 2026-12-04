using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The integration details for PayPal REST endpoints.</summary>
public class RestApiIntegration
{
    /// <summary>The REST-credential integration method.</summary>
    /// <seealso cref="RestApiIntegrationIntegrationMethod"/>
    [JsonProperty("integration_method")]
    public string? IntegrationMethod { get; set; }

    /// <summary>The rest api integration channel.</summary>
    [JsonProperty("integration_channel")]
    public string? IntegrationChannel { get; set; }

    /// <summary>The type of REST-endpoint integration. To integrate with Braintree v.zero for PayPal REST endpoints, specify <c>third_party_details</c>.</summary>
    /// <seealso cref="RestApiIntegrationIntegrationType"/>
    [JsonProperty("integration_type")]
    public string? IntegrationType { get; set; }

    /// <summary>The integration details for PayPal first party REST endpoints.</summary>
    [JsonProperty("first_party_details")]
    public FirstPartyDetails? FirstPartyDetails { get; set; }

    /// <summary>The integration details for PayPal REST endpoints.</summary>
    [JsonProperty("third_party_details")]
    public ThirdPartyDetails? ThirdPartyDetails { get; set; }
}
