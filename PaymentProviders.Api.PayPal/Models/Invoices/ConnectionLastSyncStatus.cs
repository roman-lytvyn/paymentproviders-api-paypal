namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the last sync. This property supports Unicode.</summary>
public static class ConnectionLastSyncStatus
{
    public const string InProgress = "IN_PROGRESS";

    public const string Success = "SUCCESS";

    public const string Failed = "FAILED";
}
