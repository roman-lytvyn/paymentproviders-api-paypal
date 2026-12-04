using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Taxes applied to this item. Tax is displayed separately to customers during checkout.</summary>
public class PaymentLinkTax
{
    /// <summary>Internal label for this tax (e.g., "Sales Tax", "VAT"). Not visible to customer.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The method used to calculate this tax.</summary>
    /// <seealso cref="PaymentLinkTaxType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The tax amount or reference. For PERCENTAGE, enter the numeric percentage value (e.g., "10" for 10%). For PREFERENCE, must be set to "PROFILE". Maximum 20 characters.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
