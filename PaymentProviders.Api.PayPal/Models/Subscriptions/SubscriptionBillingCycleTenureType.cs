namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tenure type of the billing cycle. In case of a plan having trial cycle, only 2 trial cycles are allowed per plan.</summary>
public static class SubscriptionBillingCycleTenureType
{
    /// <summary>A regular billing cycle.</summary>
    public const string Regular = "REGULAR";

    /// <summary>A trial billing cycle.</summary>
    public const string Trial = "TRIAL";
}
