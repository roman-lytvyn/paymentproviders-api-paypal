using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The breakdown details for the amount. Includes the gross, tax, fee, and shipping amounts.</summary>
public class SubscriptionAmountWithBreakdown
{
    /// <summary>The amount for this transaction.</summary>
    [JsonProperty("gross_amount")]
    public Money? GrossAmount { get; set; }

    /// <summary>The item total for the transaction.</summary>
    [JsonProperty("total_item_amount")]
    public Money? TotalItemAmount { get; set; }

    /// <summary>The fee details for the transaction.</summary>
    [JsonProperty("fee_amount")]
    public Money? FeeAmount { get; set; }

    /// <summary>The shipping amount for the transaction.</summary>
    [JsonProperty("shipping_amount")]
    public Money? ShippingAmount { get; set; }

    /// <summary>The tax amount for the transaction.</summary>
    [JsonProperty("tax_amount")]
    public Money? TaxAmount { get; set; }

    /// <summary>The net amount that the payee receives for this transaction in their PayPal account. The net amount is computed as <c>gross_amount</c> minus the <c>paypal_fee</c>.</summary>
    [JsonProperty("net_amount")]
    public Money? NetAmount { get; set; }
}
