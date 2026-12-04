namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of the money movement.</summary>
public static class MoneyMovementType
{
    /// <summary>The money movement is a debit transaction.</summary>
    public const string Debit = "DEBIT";

    /// <summary>The money movement is a credit transaction.</summary>
    public const string Credit = "CREDIT";
}
