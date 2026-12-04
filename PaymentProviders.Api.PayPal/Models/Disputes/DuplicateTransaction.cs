using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The duplicate transaction details.</summary>
public class DuplicateTransaction
{
    /// <summary>If <c>true</c>, indicates that a duplicate transaction was received.</summary>
    [JsonProperty("received_duplicate")]
    public bool? ReceivedDuplicate { get; set; }

    /// <summary>The transaction details for the original transaction, when the dispute reason is <c>DUPLICATE_TRANSACTION</c>. Currently, contains only the date and amount.</summary>
    [JsonProperty("original_transaction")]
    public TransactionInfo? OriginalTransaction { get; set; }
}
