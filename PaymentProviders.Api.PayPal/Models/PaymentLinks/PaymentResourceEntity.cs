using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Payment resource details.</summary>
public class PaymentResourceEntity
{
    /// <summary>Determines how the payment resource is presented to customers. Currently, only LINK is supported, which generates a PayPal-hosted payment page with a shareable URL. This value is immutable after creation.</summary>
    [JsonProperty("integration_mode")]
    public string? IntegrationMode { get; set; }

    /// <summary>The type of payment resource. Once a payment resource is created, this field cannot be changed.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Indicates if the payment resource can be used multiple times or only once.</summary>
    [JsonProperty("reusable")]
    public string? Reusable { get; set; }

    /// <summary>URL to which the customer is redirected after completing the transaction.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>List of individual item in payment resource.</summary>
    [JsonProperty("line_items")]
    public List<PaymentLinkLineItem>? LineItems { get; set; }
}
