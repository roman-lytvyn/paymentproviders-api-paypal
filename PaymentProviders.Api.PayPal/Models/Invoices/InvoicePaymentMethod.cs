namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment mode or method through which the invoicer can accept the payments.</summary>
public static class InvoicePaymentMethod
{
    /// <summary>Payments can be received through bank transfers.</summary>
    public const string BankTransfer = "BANK_TRANSFER";

    /// <summary>Payments can be received as cash.</summary>
    public const string Cash = "CASH";

    /// <summary>Payments can be received as check.</summary>
    public const string Check = "CHECK";

    /// <summary>Payments can be received through credit card payments.</summary>
    public const string CreditCard = "CREDIT_CARD";

    /// <summary>Payments can be received through debit card payments.</summary>
    public const string DebitCard = "DEBIT_CARD";

    /// <summary>Payments can be received through paypal payments.</summary>
    public const string Paypal = "PAYPAL";

    /// <summary>Payments can be received through wire transfer.</summary>
    public const string WireTransfer = "WIRE_TRANSFER";

    /// <summary>Payments can be received through other modes.</summary>
    public const string Other = "OTHER";
}
