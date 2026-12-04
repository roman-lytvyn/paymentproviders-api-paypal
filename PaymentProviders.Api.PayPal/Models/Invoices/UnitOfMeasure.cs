namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The unit of measure for the invoiced item.</summary>
public static class UnitOfMeasure
{
    /// <summary>The unit of measure is quantity. This invoice template is typically used for physical goods.</summary>
    public const string Quantity = "QUANTITY";

    /// <summary>The unit of measure is hours. This invoice template is typically used for services.</summary>
    public const string Hours = "HOURS";

    /// <summary>The unit of measure is amount. This invoice template is typically used when only amount is required.</summary>
    public const string Amount = "AMOUNT";
}
