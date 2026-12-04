using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customizes the payer experience during the approval process for payment with PayPal. Note: Partners and Marketplaces might configure <c>brand_name</c> and <c>shipping_preference</c> during partner account setup, which overrides the request values.</summary>
public class PaypalWalletExperienceContext
{
    /// <summary>The label that overrides the business name in the PayPal account on the PayPal site. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>The BCP 47-formatted locale of pages that the PayPal payment experience shows. PayPal supports a five-character code. For example, <c>da-DK</c>, <c>he-IL</c>, <c>id-ID</c>, <c>ja-JP</c>, <c>no-NO</c>, <c>pt-BR</c>, <c>ru-RU</c>, <c>sv-SE</c>, <c>th-TH</c>, <c>zh-CN</c>, <c>zh-HK</c>, or <c>zh-TW</c>.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>The location from which the shipping address is derived.</summary>
    /// <seealso cref="PaypalWalletExperienceContextShippingPreference"/>
    [JsonProperty("shipping_preference")]
    public string? ShippingPreference { get; set; }

    /// <summary>The preference to display the contact information (buyer’s shipping email &amp; phone number) on PayPal's checkout for easy merchant-buyer communication.</summary>
    /// <seealso cref="PaypalWalletExperienceContextContactPreference"/>
    [JsonProperty("contact_preference")]
    public string? ContactPreference { get; set; }

    /// <summary>The URL where the customer will be redirected upon approving a payment.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the customer will be redirected upon cancelling the payment approval.</summary>
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }

    /// <summary>Merchants can use this to switch buyers from their website/application to the PayPal consumer app to review and approve the transaction.</summary>
    [JsonProperty("app_switch_context")]
    public AppSwitchContext? AppSwitchContext { get; set; }

    /// <summary>The type of landing page to show on the PayPal site for customer checkout.</summary>
    /// <seealso cref="PaypalWalletExperienceContextLandingPage"/>
    [JsonProperty("landing_page")]
    public string? LandingPage { get; set; }

    /// <summary>Configures a Continue or Pay Now checkout flow.</summary>
    /// <seealso cref="PaypalWalletExperienceContextUserAction"/>
    [JsonProperty("user_action")]
    public string? UserAction { get; set; }

    /// <summary>The merchant-preferred payment methods.</summary>
    /// <seealso cref="PaypalWalletExperienceContextPaymentMethodPreference"/>
    [JsonProperty("payment_method_preference")]
    public string? PaymentMethodPreference { get; set; }

    /// <summary>Merchant provided Order Update callback configuration for PayPal Wallet.PayPal will call back merchant when the specified event occurs.we recommend merchants to pass both the shipping_options and shipping_address callback events. Not supported when <c>shipping.type</c> is specified or when 'application_context.shipping_preference' is set as 'NO_SHIPPING' or 'SET_PROVIDED_ADDRESS'.</summary>
    [JsonProperty("order_update_callback_config")]
    public CallbackConfiguration? OrderUpdateCallbackConfig { get; set; }

    /// <summary>DEPRECATED. Vault Instruction on action to be performed after a successful payer approval.</summary>
    /// <seealso cref="VaultInstruction"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("vault_instruction")]
    public string? VaultInstruction { get; set; }
}
