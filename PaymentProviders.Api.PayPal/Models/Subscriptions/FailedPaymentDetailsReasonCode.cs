namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The reason code for the payment failure.</summary>
public static class FailedPaymentDetailsReasonCode
{
    /// <summary>PayPal declined the payment due to one or more customer issues.</summary>
    public const string PaymentDenied = "PAYMENT_DENIED";

    /// <summary>An internal server error has occurred.</summary>
    public const string InternalServerError = "INTERNAL_SERVER_ERROR";

    /// <summary>The payee account is not in good standing and cannot receive payments.</summary>
    public const string PayeeAccountRestricted = "PAYEE_ACCOUNT_RESTRICTED";

    /// <summary>The payer account is not in good standing and cannot make payments.</summary>
    public const string PayerAccountRestricted = "PAYER_ACCOUNT_RESTRICTED";

    /// <summary>Payer cannot pay for this transaction.</summary>
    public const string PayerCannotPay = "PAYER_CANNOT_PAY";

    /// <summary>The transaction exceeds the payer's sending limit.</summary>
    public const string SendingLimitExceeded = "SENDING_LIMIT_EXCEEDED";

    /// <summary>The transaction exceeds the receiver's receiving limit.</summary>
    public const string TransactionReceivingLimitExceeded = "TRANSACTION_RECEIVING_LIMIT_EXCEEDED";

    /// <summary>The transaction is declined due to a currency mismatch.</summary>
    public const string CurrencyMismatch = "CURRENCY_MISMATCH";
}
