using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice policy and agreement setting.</summary>
public class InvoicePolicyAndAgreementSetting
{
    /// <summary>The field names for the policy and agreement details in the invoice.</summary>
    /// <seealso cref="InvoicePolicyAndAgreementSettingsField"/>
    [JsonProperty("field_name")]
    public string? FieldName { get; set; }

    /// <summary>The display preference of the field.</summary>
    [JsonProperty("display_preference")]
    public DisplayPreference? DisplayPreference { get; set; }
}
