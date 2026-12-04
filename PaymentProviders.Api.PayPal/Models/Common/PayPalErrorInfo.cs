using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The error details.</summary>
public class PayPalErrorInfo
{
    /// <summary>The human-readable, unique name of the error.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The message that describes the error.</summary>
    [JsonProperty("message")]
    public string? Message { get; set; }

    /// <summary>The PayPal internal ID. Used for correlation purposes.</summary>
    [JsonProperty("debug_id")]
    public string? DebugId { get; set; }

    /// <summary>The information link, or URI, that shows detailed information about this error for the developer.</summary>
    [JsonProperty("information_link")]
    public string? InformationLink { get; set; }

    /// <summary>An array of additional details about the error.</summary>
    [JsonProperty("details")]
    public List<PayPalErrorInfoDetails>? Details { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
