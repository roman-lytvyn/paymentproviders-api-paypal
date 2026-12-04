namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates whether the service was started or cancelled.</summary>
public static class ServiceDetailsServiceStarted
{
    /// <summary>The service was started.</summary>
    public const string Yes = "YES";

    /// <summary>The service was not started.</summary>
    public const string No = "NO";

    /// <summary>The service was cancelled.</summary>
    public const string Cancelled = "CANCELLED";
}
