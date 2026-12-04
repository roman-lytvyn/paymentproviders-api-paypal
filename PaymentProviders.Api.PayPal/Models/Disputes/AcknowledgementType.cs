namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of acknowledgement allowed for the merchant after the customer has returned the item. The merchant can update whether the item was received and is as expected or if the item was not received.</summary>
public static class AcknowledgementType
{
    /// <summary>The merchant has received the item returned by the customer.</summary>
    public const string ItemReceived = "ITEM_RECEIVED";

    /// <summary>The merchant has not received the item.</summary>
    public const string ItemNotReceived = "ITEM_NOT_RECEIVED";

    /// <summary>The items returned by the customer were damaged.</summary>
    public const string Damaged = "DAMAGED";

    /// <summary>The package was empty or the goods were different from what was expected.</summary>
    public const string EmptyPackageOrDifferent = "EMPTY_PACKAGE_OR_DIFFERENT";

    /// <summary>The package did not have all the items that were expected.</summary>
    public const string MissingItems = "MISSING_ITEMS";
}
