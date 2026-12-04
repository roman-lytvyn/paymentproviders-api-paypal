using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Returns invoice connection status with timestamp per invoice.</summary>
public class InvoiceConnectionDetails
{
    /// <summary>The ID of the invoice. This property supports Unicode.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>An array of connection-level details.</summary>
    [JsonProperty("connection_status")]
    public List<Connections>? ConnectionStatus { get; set; }
}
