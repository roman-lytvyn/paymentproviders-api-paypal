using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tax levied by a government on the purchase of goods or services.</summary>
public class ItemDetailTaxAmount
{
    /// <summary>The tax levied by a government on the purchase of goods or services.</summary>
    [JsonProperty("tax_amount")]
    public Money? TaxAmount { get; set; }
}
