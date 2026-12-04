namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The time unit for the recurring invoice cycle interval. Used together with interval_count to determine the frequency of invoice generation.</summary>
public static class PlanFrequencyIntervalUnit
{
    /// <summary>A daily cycle.</summary>
    public const string Day = "DAY";

    /// <summary>A weekly cycle.</summary>
    public const string Week = "WEEK";

    /// <summary>A monthly cycle.</summary>
    public const string Month = "MONTH";

    /// <summary>A yearly cycle.</summary>
    public const string Year = "YEAR";
}
