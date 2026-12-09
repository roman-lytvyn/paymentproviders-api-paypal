using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The sender-created payout to a recipient.</summary>
public class PayoutItemRequest
{
    /// <summary>The recipient type. Value is: <c>EMAIL</c>. The unencrypted email. Value is a string of up to 127 single-byte characters. <c>PHONE</c>. The unencrypted phone number. Note: The PayPal sandbox does not support the <c>PHONE</c> recipient type. <c>PAYPAL_ID</c>. The encrypted PayPal account number. <c>USER_HANDLE</c>. User handle (or) Username associated with Venmo account. If the <c>sender_batch_header</c> includes the <c>recipient_type</c> attribute, payout items use the <c>recipient_type</c> of the <c>sender_batch_header</c>, unless a payout item has its own <c>recipient_type</c> attribute. If the <c>sender_batch_header</c> omits the <c>recipient_type</c> attribute, each payout item must include its own <c>recipient_type</c> value.</summary>
    [JsonProperty("recipient_type")]
    public string? RecipientType { get; set; }

    /// <summary>The currency and amount to pay the receiver.</summary>
    [JsonProperty("amount")]
    public Currency? Amount { get; set; }

    /// <summary>The sender-specified note for notifications. Supports up to 4000 ASCII characters and 1000 non-ASCII characters.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The receiver of the payment. Corresponds to the <c>recipient_type</c> value in the request. Max value of up to 127 single-byte characters.</summary>
    [JsonProperty("receiver")]
    public string? Receiver { get; set; }

    /// <summary>The sender-specified ID number. Tracks the payout in an accounting system.</summary>
    [JsonProperty("sender_item_id")]
    public string? SenderItemId { get; set; }

    /// <summary>The recipient wallet.</summary>
    [JsonProperty("recipient_wallet")]
    public string? RecipientWallet { get; set; }

    /// <summary>Captures additional notification modes to reach out to the receiver regarding this payment.</summary>
    [JsonProperty("alternate_notification_method")]
    public AlternateNotificationMethod? AlternateNotificationMethod { get; set; }

    /// <summary>The language in which to show the payout recipient's email message. Used only when the recipient does not have a PayPal account. If you omit the language or provide invalid language and the recipient does not have a PayPal account, the email message is sent in the language of the merchant's PayPal account.</summary>
    [JsonProperty("notification_language")]
    public string? NotificationLanguage { get; set; }

    /// <summary>Metadata for accepting additional information from merchants to Venmo.</summary>
    [JsonProperty("application_context")]
    public PayoutApplicationContext? ApplicationContext { get; set; }

    /// <summary>The purpose of the transaction.</summary>
    /// <seealso cref="PayoutPurpose"/>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }
}
