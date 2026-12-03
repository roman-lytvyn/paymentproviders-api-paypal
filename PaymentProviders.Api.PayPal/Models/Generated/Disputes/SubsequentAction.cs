using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The subsequent action.</summary>
public class SubsequentAction
{
    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<DisputeLinkDescription>? Links { get; set; }
}
