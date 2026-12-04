using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>This lists last sync status and connection platform name.</summary>
public class Connection
{
    /// <summary>The name of the platform. This property supports Unicode. The pattern is not provided because the value is defined by an external party.</summary>
    [JsonProperty("platform_name")]
    public string? PlatformName { get; set; }

    /// <summary>The date and time when the resource is last synced with the accounting platform. This property supports Unicode.</summary>
    [JsonProperty("last_sync_time")]
    public string? LastSyncTime { get; set; }

    /// <summary>The status of the last sync. This property supports Unicode.</summary>
    /// <seealso cref="ConnectionLastSyncStatus"/>
    [JsonProperty("last_sync_status")]
    public string? LastSyncStatus { get; set; }
}
