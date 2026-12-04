using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template item setting. Sets a template as the default template or edit template.</summary>
public class TemplateItemSetting
{
    /// <summary>The field name in <c>template_data</c> for which to map corresponding display preferences.</summary>
    /// <seealso cref="TemplateItemField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The template display preference.</summary>
    [JsonProperty("display_preference")]
    public TemplateDisplayPreference? DisplayPreference { get; set; }
}
