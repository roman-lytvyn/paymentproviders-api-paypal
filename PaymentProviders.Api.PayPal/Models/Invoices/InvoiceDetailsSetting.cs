using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice details setting.</summary>
public class InvoiceDetailsSetting
{
    /// <summary>The field names for the invoice details.</summary>
    /// <seealso cref="InvoiceDetailsSettingsField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The display preference of the field.</summary>
    [JsonProperty("display_preference")]
    public DisplayPreference? DisplayPreference { get; set; }
}
