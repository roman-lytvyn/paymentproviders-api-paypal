using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The application context, which customizes the payer experience during the subscription approval process with PayPal.</summary>
public class ApplicationContext
{
    /// <summary>The label that overrides the business name in the PayPal account on the PayPal site.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>The BCP 47-formatted locale of pages that the PayPal payment experience shows. PayPal supports a five-character code. For example, <c>da-DK</c>, <c>he-IL</c>, <c>id-ID</c>, <c>ja-JP</c>, <c>no-NO</c>, <c>pt-BR</c>, <c>ru-RU</c>, <c>sv-SE</c>, <c>th-TH</c>, <c>zh-CN</c>, <c>zh-HK</c>, or <c>zh-TW</c>.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The location from which the shipping address is derived.</summary>
    /// <seealso cref="ApplicationContextShippingPreference"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("shipping_preference")]
    public string? ShippingPreference { get; set; }

    /// <summary>Configures the label name to <c>Continue</c> or <c>Subscribe Now</c> for subscription consent experience.</summary>
    /// <seealso cref="ApplicationContextUserAction"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("user_action")]
    public string? UserAction { get; set; }

    /// <summary>The customer and merchant payment preferences.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("payment_method")]
    public ApplicationContextPaymentMethod? PaymentMethod { get; set; }

    /// <summary>The URL where the customer is redirected after the customer approves the payment.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the customer is redirected after the customer cancels the payment.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }
}
