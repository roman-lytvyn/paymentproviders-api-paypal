namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The method used to calculate shipping costs.</summary>
public static class PaymentLinkShippingType
{
    /// <summary>Applies a fixed shipping fee regardless of quantity (e.g., $5.00 whether customer buys 1 or 10 units).</summary>
    public const string Flat = "FLAT";

    /// <summary>Percentage shipping type eg "10" for 10%.</summary>
    public const string Percentage = "PERCENTAGE";

    /// <summary>Calculates shipping based on the merchant's PayPal account shipping settings. Requires merchant to have shipping rates configured in their PayPal Business Settings.</summary>
    public const string Preference = "PREFERENCE";
}
