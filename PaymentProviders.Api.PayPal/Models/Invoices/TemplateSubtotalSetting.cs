using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template subtotal setting. Includes the field name and display preference.</summary>
public class TemplateSubtotalSetting
{
    /// <summary>The field name in <c>template_data</c> for which to map corresponding display preferences.</summary>
    /// <seealso cref="TemplateSubtotalField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The template display preference.</summary>
    [JsonProperty("display_preference")]
    public TemplateDisplayPreference? DisplayPreference { get; set; }
}
