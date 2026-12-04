using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The one-time charge info at the time of checkout.</summary>
public class OneTimeCharges
{
    /// <summary>The setup fee for the recurring plan.</summary>
    [JsonProperty("setup_fee")]
    public Money? SetupFee { get; set; }

    /// <summary>The shipping amount due at the time of checkout.</summary>
    [JsonProperty("shipping_amount")]
    public Money? ShippingAmount { get; set; }

    /// <summary>The taxes due at the time of checkout.</summary>
    [JsonProperty("taxes")]
    public Money? Taxes { get; set; }

    /// <summary>The product price for any one-time product purchased at the time of checkout.</summary>
    [JsonProperty("product_price")]
    public Money? ProductPrice { get; set; }

    /// <summary>The subtotal at the time of checkout. This is calculated by using the formula x + y + z where x is first-recurring-charge, y is setup-fee and z is item-price.</summary>
    [JsonProperty("subtotal")]
    public Money? Subtotal { get; set; }

    /// <summary>The total amount at the time of checkout. This is calculated by using the formula x + y + z where x is subtotal, y is shipping-amount and z is taxes.</summary>
    [JsonProperty("total_amount")]
    public Money? TotalAmount { get; set; }
}
