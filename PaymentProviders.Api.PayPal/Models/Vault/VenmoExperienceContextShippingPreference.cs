namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The shipping preference. This only applies to PayPal payment source.</summary>
public static class VenmoExperienceContextShippingPreference
{
    /// <summary>Use the payer-provided shipping address on the PayPal site.</summary>
    public const string GetFromFile = "GET_FROM_FILE";

    /// <summary>Redact the shipping address from the PayPal site. Recommended for digital goods.</summary>
    public const string NoShipping = "NO_SHIPPING";

    /// <summary>Use the merchant/platform-provided address. The payer cannot change this address on the PayPal site. If the merchant does not pass an address, the customer can choose the address on the PayPal site.</summary>
    public const string SetProvidedAddress = "SET_PROVIDED_ADDRESS";
}
