using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Details shared by Google for the merchant to be shared with PayPal. This is required to process the transaction using the Google Pay payment method.</summary>
public class GooglePayDecryptedTokenData
{
    /// <summary>A unique ID that identifies the message in case it needs to be revoked or located at a later time.</summary>
    [JsonProperty("message_id")]
    public string? MessageId { get; set; }

    /// <summary>Date and time at which the message expires as UTC milliseconds since epoch. Integrators should reject any message that's expired.</summary>
    [JsonProperty("message_expiration")]
    public string? MessageExpiration { get; set; }

    /// <summary>The type of the payment credential. Currently, only CARD is supported.</summary>
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }

    /// <summary>Google Pay tokenized credit card used to pay.</summary>
    [JsonProperty("card")]
    public GooglePayCard? Card { get; set; }

    /// <summary>Authentication Method which is used for the card transaction.</summary>
    /// <seealso cref="GooglePayDecryptedTokenDataAuthenticationMethod"/>
    [JsonProperty("authentication_method")]
    public string? AuthenticationMethod { get; set; }

    /// <summary>Base-64 cryptographic identifier used by card schemes to validate the token verification result. This is a conditionally required field if authentication_method is CRYPTOGRAM_3DS.</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>Electronic Commerce Indicator may not always be present. It is only returned for tokens on the Visa card network. This value is passed through in the payment authorization request.</summary>
    [JsonProperty("eci_indicator")]
    public string? EciIndicator { get; set; }
}
