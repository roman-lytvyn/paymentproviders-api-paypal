using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The billing issue details.</summary>
public class BillingDisputesProperties
{
    /// <summary>The duplicate transaction details.</summary>
    [JsonProperty("duplicate_transaction")]
    public DuplicateTransaction? DuplicateTransaction { get; set; }

    /// <summary>The incorrect transaction amount details.</summary>
    [JsonProperty("incorrect_transaction_amount")]
    public IncorrectTransactionAmount? IncorrectTransactionAmount { get; set; }

    /// <summary>The payment by other means details.</summary>
    [JsonProperty("payment_by_other_means")]
    public PaymentByOtherMeans? PaymentByOtherMeans { get; set; }

    /// <summary>The credit not processed details.</summary>
    [JsonProperty("credit_not_processed")]
    public CreditNotProcessed? CreditNotProcessed { get; set; }

    /// <summary>The recurring billing canceled details.</summary>
    [JsonProperty("canceled_recurring_billing")]
    public CanceledRecurringBilling? CanceledRecurringBilling { get; set; }
}
