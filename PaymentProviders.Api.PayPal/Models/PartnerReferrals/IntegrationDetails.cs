using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The integration details for the partner and customer relationship. Required if <c>operation</c> is <c>API_INTEGRATION</c>.</summary>
public class IntegrationDetails
{
    /// <summary>The integration details for PayPal CLASSIC endpoints.</summary>
    [JsonProperty("classic_api_integration")]
    public Dictionary<string, dynamic>? ClassicApiIntegration { get; set; }

    /// <summary>The integration details for PayPal REST endpoints.</summary>
    [JsonProperty("rest_api_integration")]
    public RestApiIntegration? RestApiIntegration { get; set; }
}
