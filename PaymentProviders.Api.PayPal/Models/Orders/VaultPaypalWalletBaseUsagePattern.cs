namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Expected business/pricing model for the billing agreement.</summary>
public static class VaultPaypalWalletBaseUsagePattern
{
    /// <summary>On-demand instant payments – non-recurring, pre-paid, variable amount, variable frequency.</summary>
    public const string Immediate = "IMMEDIATE";

    /// <summary>Pay after use, non-recurring post-paid, variable amount, irregular frequency.</summary>
    public const string Deferred = "DEFERRED";

    /// <summary>Pay upfront fixed or variable amount on a fixed date before the goods/service is delivered.</summary>
    public const string RecurringPrepaid = "RECURRING_PREPAID";

    /// <summary>Pay on a fixed date based on usage or consumption after the goods/service is delivered.</summary>
    public const string RecurringPostpaid = "RECURRING_POSTPAID";

    /// <summary>Charge payer when the set amount is reached or monthly billing cycle, whichever comes first, before the goods/service is delivered.</summary>
    public const string ThresholdPrepaid = "THRESHOLD_PREPAID";

    /// <summary>Charge payer when the set amount is reached or monthly billing cycle, whichever comes first, after the goods/service is delivered.</summary>
    public const string ThresholdPostpaid = "THRESHOLD_POSTPAID";

    /// <summary>Subscription plan where the "amount due" and the "billing frequency" are fixed, and there is no defined duration with the payment due before the good/service is delivered.</summary>
    public const string SubscriptionPrepaid = "SUBSCRIPTION_PREPAID";

    /// <summary>Subscription plan where the "amount due" and the "billing frequency" are fixed, and there is no defined duration with the payment due after the goods/services are delivered.</summary>
    public const string SubscriptionPostpaid = "SUBSCRIPTION_POSTPAID";

    /// <summary>Unscheduled card on file plan where the merchant can bill buyer upfront based on an agreed logic, but "amount due" and "frequency" can vary. Inclusive of automatic reload plans.</summary>
    public const string UnscheduledPrepaid = "UNSCHEDULED_PREPAID";

    /// <summary>Unscheduled card on file plan where the merchant can bill buyer based on an agreed logic, but "amount due" and "frequency" can vary. Inclusive of automatic reload plans.</summary>
    public const string UnscheduledPostpaid = "UNSCHEDULED_POSTPAID";

    /// <summary>Merchant-managed installment plan when the "amount" to be paid and the "billing frequency" are fixed, but there is a defined number of payments with the payment due before the good/service is delivered.</summary>
    public const string InstallmentPrepaid = "INSTALLMENT_PREPAID";

    /// <summary>Merchant-managed installment plan when the "amount" to be paid and the "billing frequency" are fixed, but there is a defined number of payments with the payment due after the goods/services are delivered.</summary>
    public const string InstallmentPostpaid = "INSTALLMENT_POSTPAID";
}
