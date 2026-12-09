using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A webhook event notification.</summary>
[JsonConverter(typeof(PayPalEventConverter))]
public class PayPalEvent
{
    /// <summary>The ID of the webhook event notification.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The date and time when the webhook event notification was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The name of the resource related to the webhook notification event.</summary>
    [JsonProperty("resource_type")]
    public string? ResourceType { get; set; }

    /// <summary>The event version in the webhook notification.</summary>
    [JsonProperty("event_version")]
    public string? EventVersion { get; set; }

    /// <summary>The event that triggered the webhook event notification.</summary>
    /// <seealso cref="PayPalEventTypes"/>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>A summary description for the event notification.</summary>
    [JsonProperty("summary")]
    public string? Summary { get; set; }

    /// <summary>The resource version in the webhook notification.</summary>
    [JsonProperty("resource_version")]
    public string? ResourceVersion { get; set; }

    /// <summary>Set when the resource is of kind <c>authorization</c>.</summary>
    [JsonIgnore]
    public Authorization? Authorization { get; internal set; }

    /// <summary>Set when the resource is of kind <c>capture</c>.</summary>
    [JsonIgnore]
    public Capture? Capture { get; internal set; }

    /// <summary>Set when the resource is of kind <c>checkout-order</c>.</summary>
    [JsonIgnore]
    public Order? Order { get; internal set; }

    /// <summary>Set when the resource is of kind <c>dispute</c>.</summary>
    [JsonIgnore]
    public Dispute? Dispute { get; internal set; }

    /// <summary>Set when the resource is of kind <c>invoices</c>.</summary>
    [JsonIgnore]
    public Invoice? Invoice { get; internal set; }

    /// <summary>Set when the resource is of kind <c>payment_batch</c>.</summary>
    [JsonIgnore]
    public PayoutBatch? PayoutBatch { get; internal set; }

    /// <summary>Set when the resource is of kind <c>refund</c>.</summary>
    [JsonIgnore]
    public Refund? Refund { get; internal set; }

    /// <summary>Set when the resource is of kind <c>subscription</c>.</summary>
    [JsonIgnore]
    public Subscription? Subscription { get; internal set; }

    /// <summary>Set when the resource is of a kind without a typed property here.</summary>
    [JsonIgnore]
    public Dictionary<string, dynamic>? Other { get; internal set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
