using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice additional setting.</summary>
public class InvoiceAdditionalSetting
{
    /// <summary>The field names for additional sections in the invoice.</summary>
    /// <seealso cref="InvoiceAdditionalSettingsField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The display preference of the field.</summary>
    [JsonProperty("display_preference")]
    public DisplayPreference? DisplayPreference { get; set; }
}
