namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Type of card. i.e Credit, Debit and so on.</summary>
public static class CardType
{
    /// <summary>A credit card.</summary>
    public const string Credit = "CREDIT";

    /// <summary>A debit card.</summary>
    public const string Debit = "DEBIT";

    /// <summary>A Prepaid card.</summary>
    public const string Prepaid = "PREPAID";

    /// <summary>A store card.</summary>
    public const string Store = "STORE";

    /// <summary>Card type cannot be determined.</summary>
    public const string Unknown = "UNKNOWN";
}
