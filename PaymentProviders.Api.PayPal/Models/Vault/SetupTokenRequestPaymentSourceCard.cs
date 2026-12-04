using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A Resource representing a request to vault a Card.</summary>
public class SetupTokenRequestPaymentSourceCard
{
    /// <summary>The card holder's name as it appears on the card.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The primary account number (PAN) for the payment card.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>The card expiration year and month, in Internet date format For example: 2028-04</summary>
    [JsonProperty("expiry")]
    public string? Expiry { get; set; }

    /// <summary>The three- or four-digit security code of the card. Also known as the CVV, CVC, CVN, CVE, or CID. This parameter cannot be present in the request when <c>payment_initiator=MERCHANT</c>.</summary>
    [JsonProperty("security_code")]
    public string? SecurityCode { get; set; }

    /// <summary>The card brand or network. Typically used in the response.</summary>
    /// <seealso cref="SetupTokenRequestPaymentSourceCardBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The portable international postal address. Maps to AddressValidationMetadata and HTML 5.1 Autofilling form controls: the autocomplete attribute.</summary>
    [JsonProperty("billing_address")]
    public SetupTokenRequestPaymentSourceCardBillingAddress? BillingAddress { get; set; }

    /// <summary>The API caller can opt in to verify the payment token through PayPal offered verification services (e.g. Smart Dollar Auth, 3DS).</summary>
    /// <seealso cref="SetupTokenRequestPaymentSourceCardVerificationMethod"/>
    [JsonProperty("verification_method")]
    public string? VerificationMethod { get; set; }

    /// <summary>A resource representing an experience context of vault a card.</summary>
    [JsonProperty("experience_context")]
    public CardExperienceContext? ExperienceContext { get; set; }

    [JsonProperty("network_transaction_reference")]
    public object? NetworkTransactionReference { get; set; }
}
