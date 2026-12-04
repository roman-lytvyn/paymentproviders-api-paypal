using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The recurring billing canceled details.</summary>
public class CanceledRecurringBilling
{
    /// <summary>The currency and amount for a financial transaction, such as a balance or payment due.</summary>
    [JsonProperty("expected_refund")]
    public Money? ExpectedRefund { get; set; }

    /// <summary>The cancellation details.</summary>
    [JsonProperty("cancellation_details")]
    public CancellationDetails? CancellationDetails { get; set; }
}
