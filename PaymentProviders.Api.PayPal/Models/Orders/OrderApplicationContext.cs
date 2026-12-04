using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customizes the payer experience during the approval process for the payment with PayPal. Note: Partners and Marketplaces might configure <c>brand_name</c> and <c>shipping_preference</c> during partner account setup, which overrides the request values.</summary>
public class OrderApplicationContext
{
    /// <summary>DEPRECATED. The label that overrides the business name in the PayPal account on the PayPal site. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.brand_name</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>DEPRECATED. The BCP 47-formatted locale of pages that the PayPal payment experience shows. PayPal supports a five-character code. For example, <c>da-DK</c>, <c>he-IL</c>, <c>id-ID</c>, <c>ja-JP</c>, <c>no-NO</c>, <c>pt-BR</c>, <c>ru-RU</c>, <c>sv-SE</c>, <c>th-TH</c>, <c>zh-CN</c>, <c>zh-HK</c>, or <c>zh-TW</c>. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.locale</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

    /// <summary>DEPRECATED. DEPRECATED. The type of landing page to show on the PayPal site for customer checkout. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.landing_page</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object. DEPRECATED See Since Version payment_source.paypal.experience_context.landing_page 2.9</summary>
    /// <seealso cref="OrderApplicationContextLandingPage"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("landing_page")]
    public string? LandingPage { get; set; }

    /// <summary>DEPRECATED. DEPRECATED. The shipping preference: Displays the shipping address to the customer. Enables the customer to choose an address on the PayPal site. Restricts the customer from changing the address during the payment-approval process. . The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.shipping_preference</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object. DEPRECATED See Since Version payment_source.paypal.experience_context.shipping_preference 2.9</summary>
    /// <seealso cref="OrderApplicationContextShippingPreference"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("shipping_preference")]
    public string? ShippingPreference { get; set; }

    /// <summary>DEPRECATED. Configures a Continue or Pay Now checkout flow. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.user_action</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object.</summary>
    /// <seealso cref="OrderApplicationContextUserAction"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("user_action")]
    public string? UserAction { get; set; }

    /// <summary>DEPRECATED. The customer and merchant payment preferences. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.payment_method_selected</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object..</summary>
    [JsonProperty("payment_method")]
    public PaymentMethod? PaymentMethod { get; set; }

    /// <summary>DEPRECATED. The URL where the customer is redirected after the customer approves the payment. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.return_url</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>DEPRECATED. The URL where the customer is redirected after the customer cancels the payment. The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.cancel_url</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }

    /// <summary>DEPRECATED. Provides additional details to process a payment using a <c>payment_source</c> that has been stored or is intended to be stored (also referred to as stored_credential or card-on-file). Parameter compatibility: <c>payment_type=ONE_TIME</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>usage=FIRST</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>previous_transaction_reference</c> or <c>previous_network_transaction_reference</c> is compatible only with <c>payment_initiator=MERCHANT</c>. Only one of the parameters - <c>previous_transaction_reference</c> and <c>previous_network_transaction_reference</c> - can be present in the request. . The fields in <c>stored_payment_source</c> are now available in the <c>stored_credential</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.card.stored_credential.payment_initiator</c>). Please specify this field in the <c>payment_source</c> object instead of the <c>application_context</c> object. DEPRECATED See Since Version payment_source.card.stored_credential 2.9</summary>
    [JsonProperty("stored_payment_source")]
    public StoredPaymentSource? StoredPaymentSource { get; set; }
}
