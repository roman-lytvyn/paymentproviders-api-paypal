using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A list of webhook events.</summary>
public class EventTypeList
{
    /// <summary>An array of webhook events.</summary>
    [JsonProperty("event_types")]
    public List<EventType>? EventTypes { get; set; }
}
