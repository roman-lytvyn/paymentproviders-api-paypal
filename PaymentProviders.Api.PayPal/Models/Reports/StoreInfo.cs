using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The store information.</summary>
public class StoreInfo
{
    /// <summary>The ID of a store for a merchant in the system of record.</summary>
    [JsonProperty("store_id")]
    public string? StoreId { get; set; }

    /// <summary>The terminal ID for the checkout stand in a merchant store. For example, 45678,FPTestStore1.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }
}
