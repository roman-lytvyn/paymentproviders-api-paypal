namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The method used to calculate this tax.</summary>
public static class PaymentLinkTaxType
{
    /// <summary>Applies a flat percentage to the item amount (e.g., 10% sales tax).</summary>
    public const string Percentage = "PERCENTAGE";

    /// <summary>Calculates tax based on the merchant's PayPal account tax settings. Requires merchant to have tax rates configured in their PayPal account Settings.</summary>
    public const string Preference = "PREFERENCE";
}
