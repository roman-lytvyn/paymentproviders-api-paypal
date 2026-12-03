using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The balance and net activity summary details.</summary>
public class BalanceNetSummary
{
    /// <summary>The last refresh date for merchant/partner accounting data.</summary>
    [JsonProperty("last_refresh_date")]
    public string? LastRefreshDate { get; set; }

    /// <summary>Indicates whether the reconciliation of the merchant transaction data has passed.</summary>
    [JsonProperty("reconciliation_passed")]
    public bool? ReconciliationPassed { get; set; }

    /// <summary>The balance summaries.</summary>
    [JsonProperty("balance_summary")]
    public BalanceSummary? BalanceSummary { get; set; }

    /// <summary>The net activity details.</summary>
    [JsonProperty("net_activity")]
    public NetActivity? NetActivity { get; set; }
}
