using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template additional setting. Includes the field name and display preference.</summary>
public class TemplateAdditionalSetting
{
    /// <summary>Indicates which field or section of the invoice template this display preference applies to, as defined in <c>template_additional_settings_field.json</c>.</summary>
    /// <seealso cref="TemplateAdditionalSettingsField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The template setting display preference.</summary>
    [JsonProperty("display_preference")]
    public TemplateSettingDisplayPreference? DisplayPreference { get; set; }
}
