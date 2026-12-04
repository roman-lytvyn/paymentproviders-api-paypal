using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customizes the payer experience during the approval process for the payment.</summary>
public class ExperienceContextBaseWithoutBrandShipping
{
    /// <summary>The BCP 47-formatted locale of pages that the PayPal payment experience shows. PayPal supports a five-character code. For example, <c>da-DK</c>, <c>he-IL</c>, <c>id-ID</c>, <c>ja-JP</c>, <c>no-NO</c>, <c>pt-BR</c>, <c>ru-RU</c>, <c>sv-SE</c>, <c>th-TH</c>, <c>zh-CN</c>, <c>zh-HK</c>, or <c>zh-TW</c>.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The URL where the customer is redirected after the customer approves the payment.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the customer is redirected after the customer cancels the payment.</summary>
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }
}
