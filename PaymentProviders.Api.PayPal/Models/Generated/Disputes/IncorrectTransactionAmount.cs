using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The incorrect transaction amount details.</summary>
public class IncorrectTransactionAmount
{
    /// <summary>The currency and amount for a financial transaction, such as a balance or payment due.</summary>
    [JsonProperty("correct_transaction_amount")]
    public Money? CorrectTransactionAmount { get; set; }

    /// <summary>The correct asset quantity of the transaction.</summary>
    [JsonProperty("correct_transaction_asset")]
    public Cryptocurrency? CorrectTransactionAsset { get; set; }

    /// <summary>The date and time when the customer created the transaction, in Internet date and time format.</summary>
    [JsonProperty("correct_transaction_time")]
    public string? CorrectTransactionTime { get; set; }
}
