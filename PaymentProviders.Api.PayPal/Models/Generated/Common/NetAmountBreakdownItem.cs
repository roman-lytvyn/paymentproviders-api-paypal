using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The net amount. Returned when the currency of the refund is different from the currency of the PayPal account where the merchant holds their funds.</summary>
public class NetAmountBreakdownItem
{
    /// <summary>The net amount debited from the merchant's PayPal account.</summary>
    [JsonProperty("payable_amount")]
    public Money? PayableAmount { get; set; }

    /// <summary>The converted payable amount.</summary>
    [JsonProperty("converted_amount")]
    public Money? ConvertedAmount { get; set; }

    /// <summary>The exchange rate that determines the amount that was debited from the merchant's PayPal account.</summary>
    [JsonProperty("exchange_rate")]
    public ExchangeRate? ExchangeRate { get; set; }
}
