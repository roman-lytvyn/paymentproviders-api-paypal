using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The error details. Required for client-side <c>4XX</c> errors.</summary>
public class PayPalErrorInfoDetails
{
    /// <summary>The field that caused the error. If this field is in the body, set this value to the field's JSON pointer value. Required for client-side errors.</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The value of the field that caused the error.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>The location of the field that caused the error. Value is <c>body</c>, <c>path</c>, or <c>query</c>.</summary>
    [JsonProperty("location")]
    public string? Location { get; set; }

    /// <summary>The unique, fine-grained application-level error code.</summary>
    [JsonProperty("issue")]
    public string? Issue { get; set; }

    /// <summary>The human-readable description for an issue. The description can change over the lifetime of an API, so clients must not depend on this value.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>An array of request-related HATEOAS links that are either relevant to the issue by providing additional information or offering potential resolutions.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
