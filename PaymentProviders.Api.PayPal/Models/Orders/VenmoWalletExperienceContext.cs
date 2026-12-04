using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customizes the buyer experience during the approval process for payment with Venmo. Note: Partners and Marketplaces might configure <c>shipping_preference</c> during partner account setup, which overrides the request values.</summary>
public class VenmoWalletExperienceContext
{
    /// <summary>The business name of the merchant. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>The location from which the shipping address is derived.</summary>
    /// <seealso cref="VenmoWalletExperienceContextShippingPreference"/>
    [JsonProperty("shipping_preference")]
    public string? ShippingPreference { get; set; }

    /// <summary>Merchant provided Order Update callback configuration for Venmo Wallet.Venmo will call back merchant when the specified event occurs.we recommend merchants to pass both the shipping_options and shipping_address callback events. Not supported when <c>shipping.type</c> is specified or when 'application_context.shipping_preference' is set as 'NO_SHIPPING' or 'SET_PROVIDED_ADDRESS'.</summary>
    [JsonProperty("order_update_callback_config")]
    public CallbackConfiguration? OrderUpdateCallbackConfig { get; set; }

    /// <summary>Configures a Continue or Pay Now checkout flow.</summary>
    /// <seealso cref="VenmoWalletExperienceContextUserAction"/>
    [JsonProperty("user_action")]
    public string? UserAction { get; set; }
}
