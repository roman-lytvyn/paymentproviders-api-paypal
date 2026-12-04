using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The audit metadata. Captures all template actions on create and update.</summary>
public class TemplateMetadata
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
}
