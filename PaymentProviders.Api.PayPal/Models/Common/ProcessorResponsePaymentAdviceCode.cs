namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The declined payment transactions might have payment advice codes. The card networks, like Visa and Mastercard, return payment advice codes.</summary>
public static class ProcessorResponsePaymentAdviceCode
{
    /// <summary>For Mastercard, expired card account upgrade or portfolio sale conversion. Obtain new account information before next billing cycle.</summary>
    public const string _01 = "01";

    /// <summary>For Mastercard, over credit limit or insufficient funds. Retry the transaction 72 hours later. For Visa, the card holder wants to stop only one specific payment in the recurring payment relationship. The merchant must NOT resubmit the same transaction. The merchant can continue the billing process in the subsequent billing period.</summary>
    public const string _02 = "02";

    /// <summary>For Mastercard, account closed as fraudulent. Obtain another type of payment from customer due to account being closed or fraud. Possible reason: Account closed as fraudulent. For Visa, the card holder wants to stop all recurring payment transactions for a specific merchant. Stop recurring payment requests.</summary>
    public const string _03 = "03";

    /// <summary>For Mastercard, token requirements not fulfilled for this token type.</summary>
    public const string _04 = "04";

    /// <summary>For Mastercard, the card holder has been unsuccessful at canceling recurring payment through merchant. Stop recurring payment requests. For Visa, all recurring payments were canceled for the card number requested. Stop recurring payment requests.</summary>
    public const string _21 = "21";

    /// <summary>For Mastercard, merchant does not qualify for product code.</summary>
    public const string _22 = "22";

    /// <summary>For Mastercard, retry after 1 hour.</summary>
    public const string _24 = "24";

    /// <summary>For Mastercard, retry after 24 hours.</summary>
    public const string _25 = "25";

    /// <summary>For Mastercard, retry after 2 days.</summary>
    public const string _26 = "26";

    /// <summary>For Mastercard, retry after 4 days.</summary>
    public const string _27 = "27";

    /// <summary>For Mastercard, retry after 6 days.</summary>
    public const string _28 = "28";

    /// <summary>For Mastercard, retry after 8 days.</summary>
    public const string _29 = "29";

    /// <summary>For Mastercard, retry after 10 days .</summary>
    public const string _30 = "30";

    /// <summary>For Mastercard, consumer non-reloadable prepaid card.</summary>
    public const string _40 = "40";

    /// <summary>For Mastercard, consumer multi-use virtual card number.</summary>
    public const string _43 = "43";
}
