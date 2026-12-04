using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Detailed response for Payment resource, which include code snippets for payment resources.</summary>
public class PaymentResourceDetailedResponse
{
    /// <summary>Unique identifier for the payment resource (link or button).</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The generated payment link URL for the transaction (present if integration_mode is link).</summary>
    [JsonProperty("payment_link")]
    public string? PaymentLink { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }

    /// <summary>The date and time that this payment resource was created.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time that the payment resource was updated.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>Status of the payment resource.</summary>
    /// <seealso cref="PaymentResourceDetailedResponseStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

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

    /// <summary>Code snippets holds the code needed to inject payment resources for merchant experience.</summary>
    [JsonProperty("code_snippets")]
    public CodeSnippet? CodeSnippets { get; set; }
}
