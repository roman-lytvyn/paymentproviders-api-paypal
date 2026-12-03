using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Comprehensive audit and tracking metadata that captures key lifecycle events and actions performed on the recurring invoice series, including creation, updates and cancellation.</summary>
public class RecurringMetadata
{
    /// <summary>The date and time when the resource was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The email address of the account that created the resource.</summary>
    [JsonProperty("created_by")]
    public string? CreatedBy { get; set; }

    /// <summary>The date and time when the resource was last edited, in Internet date and time format.</summary>
    [JsonProperty("last_update_time")]
    public string? LastUpdateTime { get; set; }

    /// <summary>The email address of the account that last edited the resource.</summary>
    [JsonProperty("last_updated_by")]
    public string? LastUpdatedBy { get; set; }

    /// <summary>The date and time when the recurring series was canceled, in Internet date and time format. Only populated if the series has been cancelled.</summary>
    [JsonProperty("canceled_time")]
    public string? CanceledTime { get; set; }
}
