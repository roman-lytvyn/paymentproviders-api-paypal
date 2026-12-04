namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Expected business/pricing model for the billing agreement.</summary>
public static class VaultVenmoWalletBaseUsagePattern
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
}
