using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template invoice details setting. Includes the field name and display preference for order, project, and service details.</summary>
public class TemplateDetailsSetting
{
    /// <summary>The field name for which to map corresponding display preferences.</summary>
    /// <seealso cref="TemplateDetailsSettingsField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The template setting display preference.</summary>
    [JsonProperty("display_preference")]
    public TemplateSettingDisplayPreference? DisplayPreference { get; set; }
}
