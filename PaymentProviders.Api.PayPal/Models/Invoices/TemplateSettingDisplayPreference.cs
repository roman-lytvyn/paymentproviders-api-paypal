using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template setting display preference.</summary>
public class TemplateSettingDisplayPreference
{
    /// <summary>Indicates whether to show or hide this field.</summary>
    [JsonProperty("hidden")]
    public bool? Hidden { get; set; }
}
