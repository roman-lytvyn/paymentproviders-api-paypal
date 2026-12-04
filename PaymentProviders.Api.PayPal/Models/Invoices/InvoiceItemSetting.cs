using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice item setting.</summary>
public class InvoiceItemSetting
{
    /// <summary>The field name for the invoice item.</summary>
    /// <seealso cref="InvoiceItemField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The display preference of the field.</summary>
    [JsonProperty("display_preference")]
    public DisplayPreference? DisplayPreference { get; set; }
}
