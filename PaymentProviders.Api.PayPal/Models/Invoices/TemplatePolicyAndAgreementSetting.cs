using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template policy and agreement setting. Includes the field name and display preference for policy and agreement related fields.</summary>
public class TemplatePolicyAndAgreementSetting
{
    /// <summary>The field name for which to map corresponding display preferences.</summary>
    /// <seealso cref="TemplatePolicyAndAgreementSettingsField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The template setting display preference.</summary>
    [JsonProperty("display_preference")]
    public TemplateSettingDisplayPreference? DisplayPreference { get; set; }
}
