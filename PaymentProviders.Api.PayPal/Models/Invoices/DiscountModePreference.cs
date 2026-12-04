namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Represents the user's preferred mode for creating discounts. Determines whether "One-time discount" or "Save for future invoices" is preselected when creating a new discount.</summary>
public static class DiscountModePreference
{
    /// <summary>Indicates that the user prefers creating one-time discounts by default.</summary>
    public const string OneTime = "ONE_TIME";

    /// <summary>Indicates that the user prefers saving discounts for future invoices by default.</summary>
    public const string SaveForFuture = "SAVE_FOR_FUTURE";
}
