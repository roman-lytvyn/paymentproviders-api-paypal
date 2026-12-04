using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The shipping fee for all items. Includes tax on shipping.</summary>
public class ShippingCost
{
    /// <summary>The shipping amount. Value is from <c>0</c> to <c>1000000</c>. Supports up to two decimal places.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The tax associated with the shipping.</summary>
    [JsonProperty("tax")]
    public Tax? Tax { get; set; }
}
