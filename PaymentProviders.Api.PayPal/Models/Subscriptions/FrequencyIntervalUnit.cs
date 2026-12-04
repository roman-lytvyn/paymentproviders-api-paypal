namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The interval at which the subscription is charged or billed.</summary>
public static class FrequencyIntervalUnit
{
    /// <summary>A daily billing cycle.</summary>
    public const string Day = "DAY";

    /// <summary>A weekly billing cycle.</summary>
    public const string Week = "WEEK";

    /// <summary>A monthly billing cycle.</summary>
    public const string Month = "MONTH";

    /// <summary>A yearly billing cycle.</summary>
    public const string Year = "YEAR";
}
