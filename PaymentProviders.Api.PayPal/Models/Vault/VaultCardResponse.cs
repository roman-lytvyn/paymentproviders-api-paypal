using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Full representation of a Card Payment Token including network token.</summary>
public class VaultCardResponse
{
    /// <summary>The card holder's name as it appears on the card.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The last digits of the payment card.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    /// <summary>The card brand or network. Typically used in the response.</summary>
    /// <seealso cref="VaultCardResponseBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The card expiration year and month, in Internet date format.</summary>
    [JsonProperty("expiry")]
    public string? Expiry { get; set; }

    /// <summary>Address request details.</summary>
    [JsonProperty("billing_address")]
    public CardResponseBillingAddress? BillingAddress { get; set; }

    /// <summary>Card Verification status.</summary>
    /// <seealso cref="CardVerificationStatus"/>
    [JsonProperty("verification_status")]
    public string? VerificationStatus { get; set; }

    /// <summary>Card Verification details including the authorization details and 3D SECURE details.</summary>
    [JsonProperty("verification")]
    public CardVerificationDetails? Verification { get; set; }

    /// <summary>Previous network transaction reference including id in response.</summary>
    [JsonProperty("network_transaction_reference")]
    public NetworkTransactionReferenceEntity? NetworkTransactionReference { get; set; }

    /// <summary>Results of Authentication such as 3D Secure.</summary>
    [JsonProperty("authentication_result")]
    public CardResponseAuthenticationResult? AuthenticationResult { get; set; }

    /// <summary>Bank Identification Number (BIN) details used to fund a payment.</summary>
    [JsonProperty("bin_details")]
    public BinDetails? BinDetails { get; set; }

    /// <summary>The payment card type.</summary>
    /// <seealso cref="CardType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("network_token")]
    public object? NetworkToken { get; set; }
}
