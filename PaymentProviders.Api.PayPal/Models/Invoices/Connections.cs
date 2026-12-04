using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>This object contains an array of connection details. It is used to load sync status for a user.</summary>
public class Connections
{
    /// <summary>An array of connection-level details.</summary>
    [JsonProperty("connections")]
    public List<Connection>? ConnectionsValue { get; set; }
}
