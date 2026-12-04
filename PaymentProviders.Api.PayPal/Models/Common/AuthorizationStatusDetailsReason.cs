namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The reason why the authorized status is <c>PENDING</c>.</summary>
public static class AuthorizationStatusDetailsReason
{
    /// <summary>Authorization is pending manual review.</summary>
    public const string PendingReview = "PENDING_REVIEW";

    /// <summary>Risk Filter set by the payee failed for the transaction.</summary>
    public const string DeclinedByRiskFraudFilters = "DECLINED_BY_RISK_FRAUD_FILTERS";
}
