namespace PaymentProviders.Api.PayPal.Models;

/// <summary>DEPRECATED. DEPRECATED. The shipping preference: Displays the shipping address to the customer. Enables the customer to choose an address on the PayPal site. Restricts the customer from changing the address during the payment-approval process. . The fields in <c>application_context</c> are now available in the <c>experience_context</c> object under the <c>payment_source</c> which supports them (eg. <c>payment_source.paypal.experience_context.shipping_preference</c>). Please specify this field in the <c>experience_context</c> object instead of the <c>application_context</c> object. DEPRECATED See Since Version payment_source.paypal.experience_context.shipping_preference 2.9</summary>
public static class OrderApplicationContextShippingPreference
{
    /// <summary>Use the customer-provided shipping address on the PayPal site.</summary>
    public const string GetFromFile = "GET_FROM_FILE";

    /// <summary>Redact the shipping address from the PayPal site. Recommended for digital goods.</summary>
    public const string NoShipping = "NO_SHIPPING";

    /// <summary>Use the merchant-provided address. The customer cannot change this address on the PayPal site.</summary>
    public const string SetProvidedAddress = "SET_PROVIDED_ADDRESS";
}
