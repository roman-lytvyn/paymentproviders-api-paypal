using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Invoice auto reminder configuration metadata.</summary>
public class ReminderMetadata
{
    /// <summary>Represents the date and time at which this auto reminder configuration was created.</summary>
    [JsonProperty("created_time")]
    public string? CreatedTime { get; set; }

    /// <summary>Represents the date and time at which this auto reminder configuration was last updated.</summary>
    [JsonProperty("updated_time")]
    public string? UpdatedTime { get; set; }
}
