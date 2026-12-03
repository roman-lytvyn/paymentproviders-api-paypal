using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The discount as a percent or amount at invoice level. The invoice discount amount is subtracted from the item total.</summary>
public class Discount
{
    /// <summary>The discount as a percentage value. Value is from <c>0</c> to <c>100</c>. Supports up to five decimal places.</summary>
    [JsonProperty("percent")]
    public string? Percent { get; set; }

    /// <summary>The invoice level discount amount. Value is from <c>0</c> to <c>1000000</c>. Supports up to two decimal places.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }
}
