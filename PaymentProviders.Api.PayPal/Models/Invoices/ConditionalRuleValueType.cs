namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Type of the stored discount. Used to determine whether its percentage or absolute currency value.</summary>
public static class ConditionalRuleValueType
{
    /// <summary>Percentage of discount used in invoice item or in an invoice.</summary>
    public const string Percent = "PERCENT";

    /// <summary>An absolute value of discount used in invoice item or in an invoice based on the currency in invoice.</summary>
    public const string Amount = "AMOUNT";
}
