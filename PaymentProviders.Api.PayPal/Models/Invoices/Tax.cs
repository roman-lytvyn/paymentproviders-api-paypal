using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tax information. Includes the tax name and tax rate of invoice items. The tax amount is added to the item total.</summary>
public class Tax
{
    /// <summary>The name of the tax applied on the invoice items.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The tax rate. Value is from <c>0</c> to <c>100</c>. Supports up to five decimal places.</summary>
    [JsonProperty("percent")]
    public string? Percent { get; set; }

    /// <summary>The calculated tax amount. The tax amount is added to the item total.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The tax note used to track the tax related data.</summary>
    [JsonProperty("tax_note")]
    public string? TaxNote { get; set; }
}
