using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The credit not processed details.</summary>
public class CreditNotProcessed
{
    /// <summary>The issue type.</summary>
    /// <seealso cref="CreditNotProcessedIssueType"/>
    [JsonProperty("issue_type")]
    public string? IssueType { get; set; }

    /// <summary>The currency and amount for a financial transaction, such as a balance or payment due.</summary>
    [JsonProperty("expected_refund")]
    public Money? ExpectedRefund { get; set; }

    /// <summary>The cancellation details.</summary>
    [JsonProperty("cancellation_details")]
    public CancellationDetails? CancellationDetails { get; set; }

    /// <summary>The product information.</summary>
    [JsonProperty("product_details")]
    public ProductDetails? ProductDetails { get; set; }

    /// <summary>The service details.</summary>
    [JsonProperty("service_details")]
    public ServiceDetails? ServiceDetails { get; set; }

    /// <summary>Details of Agreed Refund between customer and merchant.</summary>
    [JsonProperty("agreed_refund_details")]
    public AgreedRefundDetails? AgreedRefundDetails { get; set; }
}
