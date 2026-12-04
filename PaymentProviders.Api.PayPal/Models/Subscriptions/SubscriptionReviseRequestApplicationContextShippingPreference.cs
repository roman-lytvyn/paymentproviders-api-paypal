namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The location from which the shipping address is derived.</summary>
public static class SubscriptionReviseRequestApplicationContextShippingPreference
{
    /// <summary>Get the customer-provided shipping address on the PayPal site.</summary>
    public const string GetFromFile = "GET_FROM_FILE";

    /// <summary>Redacts the shipping address from the PayPal site. Recommended for digital goods.</summary>
    public const string NoShipping = "NO_SHIPPING";

    /// <summary>Get the merchant-provided address. The customer cannot change this address on the PayPal site. If merchant does not pass an address, customer can choose the address on PayPal pages.</summary>
    public const string SetProvidedAddress = "SET_PROVIDED_ADDRESS";
}
