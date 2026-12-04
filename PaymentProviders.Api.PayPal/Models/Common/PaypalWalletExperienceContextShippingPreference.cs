namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The location from which the shipping address is derived.</summary>
public static class PaypalWalletExperienceContextShippingPreference
{
    /// <summary>Get the customer-provided shipping address on the PayPal site.</summary>
    public const string GetFromFile = "GET_FROM_FILE";

    /// <summary>Removes the shipping address information from the API response and the Paypal site. However, the shipping.phone_number and shipping.email_address fields will still be returned to allow for digital goods delivery.</summary>
    public const string NoShipping = "NO_SHIPPING";

    /// <summary>Get the merchant-provided address. The customer cannot change this address on the PayPal site. If merchant does not pass an address, customer can choose the address on PayPal pages.</summary>
    public const string SetProvidedAddress = "SET_PROVIDED_ADDRESS";
}
