using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Runtime.Serialization;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A webhook event notification.</summary>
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

    [JsonProperty("resource")]
    private JToken? ResourceValue { get; set; }

    /// <summary>Reads the raw resource into the property for its kind; the other properties stay null.</summary>
    [OnDeserialized]
    private void ReadResource(StreamingContext context)
    {
        if (ResourceValue == null)
            return;
        switch (ResourceType)
        {
            case "authorization":
                Authorization = ResourceValue.ToObject<Authorization>();
                break;
            case "capture":
                Capture = ResourceValue.ToObject<Capture>();
                break;
            case "checkout-order":
                Order = ResourceValue.ToObject<Order>();
                break;
            case "dispute":
                Dispute = ResourceValue.ToObject<Dispute>();
                break;
            case "invoices":
                Invoice = ResourceValue.ToObject<Invoice>();
                break;
            case "payment_batch":
                PayoutBatch = ResourceValue.ToObject<PayoutBatch>();
                break;
            case "refund":
                Refund = ResourceValue.ToObject<Refund>();
                break;
            case "subscription":
                Subscription = ResourceValue.ToObject<Subscription>();
                break;
            default:
                Other = ResourceValue.ToObject<Dictionary<string, dynamic>>();
                break;
        }
    }

    /// <summary>Set when the resource is of kind <c>authorization</c>.</summary>
    [JsonIgnore]
    public Authorization? Authorization { get; private set; }

    /// <summary>Set when the resource is of kind <c>capture</c>.</summary>
    [JsonIgnore]
    public Capture? Capture { get; private set; }

    /// <summary>Set when the resource is of kind <c>checkout-order</c>.</summary>
    [JsonIgnore]
    public Order? Order { get; private set; }

    /// <summary>Set when the resource is of kind <c>dispute</c>.</summary>
    [JsonIgnore]
    public Dispute? Dispute { get; private set; }

    /// <summary>Set when the resource is of kind <c>invoices</c>.</summary>
    [JsonIgnore]
    public Invoice? Invoice { get; private set; }

    /// <summary>Set when the resource is of kind <c>payment_batch</c>.</summary>
    [JsonIgnore]
    public PayoutBatch? PayoutBatch { get; private set; }

    /// <summary>Set when the resource is of kind <c>refund</c>.</summary>
    [JsonIgnore]
    public Refund? Refund { get; private set; }

    /// <summary>Set when the resource is of kind <c>subscription</c>.</summary>
    [JsonIgnore]
    public Subscription? Subscription { get; private set; }

    /// <summary>Set when the resource is of a kind without a typed property here.</summary>
    [JsonIgnore]
    public Dictionary<string, dynamic>? Other { get; private set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
