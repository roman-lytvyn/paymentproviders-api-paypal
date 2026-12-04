using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The service details.</summary>
public class ServiceDetails
{
    /// <summary>The service description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Indicates whether the service was started or cancelled.</summary>
    /// <seealso cref="ServiceDetailsServiceStarted"/>
    [JsonProperty("service_started")]
    public string? ServiceStarted { get; set; }

    /// <summary>The customer specified note about the service usage.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>An array of sub-reasons for the service issue.</summary>
    /// <seealso cref="DefinitionsSubReasons"/>
    [JsonProperty("sub_reasons")]
    public List<string>? SubReasons { get; set; }

    /// <summary>The URL of the merchant or marketplace site where the customer purchased the service.</summary>
    [JsonProperty("purchase_url")]
    public string? PurchaseUrl { get; set; }
}
