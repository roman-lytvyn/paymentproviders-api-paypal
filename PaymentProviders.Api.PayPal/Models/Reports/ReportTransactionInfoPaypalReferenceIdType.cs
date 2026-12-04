namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The PayPal reference ID type.</summary>
public static class ReportTransactionInfoPaypalReferenceIdType
{
    /// <summary>An order ID.</summary>
    public const string Odr = "ODR";

    /// <summary>A transaction ID.</summary>
    public const string Txn = "TXN";

    /// <summary>A subscription ID.</summary>
    public const string Sub = "SUB";

    /// <summary>A pre-approved payment ID.</summary>
    public const string Pap = "PAP";
}
