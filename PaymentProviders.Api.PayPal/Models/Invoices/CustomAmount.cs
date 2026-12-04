using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The custom amount to apply to an invoice. If you include a label, you must include a custom amount.</summary>
public class CustomAmount
{
    /// <summary>The label to the custom amount of the invoice.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>The custom amount value. Value is from <c>-1000000</c> to <c>1000000</c>. Supports up to two decimal places.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }
}
