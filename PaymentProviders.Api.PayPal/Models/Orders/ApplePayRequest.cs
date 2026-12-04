using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information needed to pay using ApplePay.</summary>
public class ApplePayRequest
{
    /// <summary>ApplePay transaction identifier, this will be the unique identifier for this transaction provided by Apple. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Name on the account holder associated with apple pay.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The email address of the account holder associated with apple pay.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number, in its canonical international E.164 numbering plan format. Supports only the <c>national_number</c> property.</summary>
    [JsonProperty("phone_number")]
    public PhoneNumberWithoutCountryCode? PhoneNumber { get; set; }

    /// <summary>The decrypted payload details for the apple pay token.</summary>
    [JsonProperty("decrypted_token")]
    public ApplePayDecryptedTokenData? DecryptedToken { get; set; }

    /// <summary>Provides additional details to process a payment using a <c>card</c> that has been stored or is intended to be stored (also referred to as stored_credential or card-on-file). Parameter compatibility: <c>payment_type=ONE_TIME</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>usage=FIRST</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>previous_transaction_reference</c> or <c>previous_network_transaction_reference</c> is compatible only with <c>payment_initiator=MERCHANT</c>. Only one of the parameters - <c>previous_transaction_reference</c> and <c>previous_network_transaction_reference</c> - can be present in the request.</summary>
    [JsonProperty("stored_credential")]
    public CardStoredCredential? StoredCredential { get; set; }

    /// <summary>The PayPal-generated ID for the saved apple pay payment_source. This ID should be stored on the merchant's server so the saved payment source can be used for future transactions.</summary>
    [JsonProperty("vault_id")]
    public string? VaultId { get; set; }

    /// <summary>Additional attributes associated with apple pay.</summary>
    [JsonProperty("attributes")]
    public ApplePayAttributes? Attributes { get; set; }

    /// <summary>Customizes the payer experience during the approval process for the payment.</summary>
    [JsonProperty("experience_context")]
    public ApplePayExperienceContext? ExperienceContext { get; set; }
}
