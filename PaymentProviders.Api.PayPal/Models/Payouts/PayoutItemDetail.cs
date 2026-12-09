using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for a sender-created payout to a single recipient.</summary>
public class PayoutItemDetail
{
    /// <summary>The ID type that identifies the payment receiver.</summary>
    /// <seealso cref="PayoutRecipientType"/>
    [JsonProperty("recipient_type")]
    public string? RecipientType { get; set; }

    /// <summary>The currency and amount of payout item. Might be an integer for currencies like <c>JPY</c> that are not typically fractional or a decimal fraction for currencies like <c>TND</c> that are subdivided into thousandths. For the required number of decimal places for a currency code, see Currency codes - ISO 4217.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("amount")]
    public Currency? Amount { get; set; }

    /// <summary>The sender-specified note for notifications. Supports up to 4000 ASCII characters and 1000 non-ASCII characters.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The receiver of the payment. Corresponds to the <c>recipient_type</c> value in the request.</summary>
    [JsonProperty("receiver")]
    public string? Receiver { get; set; }

    /// <summary>A sender-specified ID number. Tracks the payout in an accounting system.</summary>
    [JsonProperty("sender_item_id")]
    public string? SenderItemId { get; set; }

    /// <summary>The name of the recipient where money is credited. For <c>UNCLAIMED</c> payments, the recipient name is populated after the payment is claimed.</summary>
    [JsonProperty("recipient_name")]
    public PayPalName? RecipientName { get; set; }

    /// <summary>The recipient wallet.</summary>
    /// <seealso cref="PayoutRecipientWallet"/>
    [JsonProperty("recipient_wallet")]
    public string? RecipientWallet { get; set; }

    /// <summary>The purpose of the transaction.</summary>
    /// <seealso cref="PayoutPurpose"/>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }
}
