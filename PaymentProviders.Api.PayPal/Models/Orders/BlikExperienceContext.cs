using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customizes the payer experience during the approval process for the BLIK payment.</summary>
public class BlikExperienceContext
{
    /// <summary>The label that overrides the business name in the PayPal account on the PayPal site. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>The BCP 47-formatted locale of pages that the PayPal payment experience shows. PayPal supports a five-character code. For example, <c>da-DK</c>, <c>he-IL</c>, <c>id-ID</c>, <c>ja-JP</c>, <c>no-NO</c>, <c>pt-BR</c>, <c>ru-RU</c>, <c>sv-SE</c>, <c>th-TH</c>, <c>zh-CN</c>, <c>zh-HK</c>, or <c>zh-TW</c>.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The location from which the shipping address is derived.</summary>
    /// <seealso cref="BlikExperienceContextShippingPreference"/>
    [JsonProperty("shipping_preference")]
    public string? ShippingPreference { get; set; }

    /// <summary>The URL where the customer is redirected after the customer approves the payment.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the customer is redirected after the customer cancels the payment.</summary>
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }

    /// <summary>The IP address of the consumer. It could be either IPv4 or IPv6.</summary>
    [JsonProperty("consumer_ip")]
    public string? ConsumerIp { get; set; }

    /// <summary>The payer's User Agent. For example, Mozilla/5.0 (Macintosh; Intel Mac OS X x.y; rv:42.0).</summary>
    [JsonProperty("consumer_user_agent")]
    public string? ConsumerUserAgent { get; set; }
}
