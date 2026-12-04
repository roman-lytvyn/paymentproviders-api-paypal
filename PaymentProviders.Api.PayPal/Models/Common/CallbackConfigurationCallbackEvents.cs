namespace PaymentProviders.Api.PayPal.Models;

/// <summary>CallBack event.</summary>
public static class CallbackConfigurationCallbackEvents
{
    /// <summary>When Buyer changes or selects the shipping address on the PayPal/Venmo buyer approval flow , PayPal/Venmo will call merchant with the callback URL to update order totals.</summary>
    public const string ShippingAddress = "SHIPPING_ADDRESS";

    /// <summary>When Buyer changes or selects the shipping options on the PayPal/Venmo buyer approval flow , PayPal/Venmo will call merchant with the callback URL to update order totals.</summary>
    public const string ShippingOptions = "SHIPPING_OPTIONS";
}
