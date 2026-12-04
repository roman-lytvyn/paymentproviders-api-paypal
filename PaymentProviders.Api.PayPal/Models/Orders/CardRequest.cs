using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment card to use to fund a payment. Can be a credit or debit card. Note: Passing card number, cvv and expiry directly via the API requires PCI SAQ D compliance. *PayPal offers a mechanism by which you do not have to take on the PCI SAQ D burden by using hosted fields - refer to this Integration Guide*.</summary>
public class CardRequest
{
    /// <summary>The PayPal-generated ID for the card.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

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

    /// <summary>The last digits of the payment card.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    /// <summary>The card brand or network. Typically used in the response. DEPRECATED See type</summary>
    /// <seealso cref="CardRequestCardType"/>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>The payment card type.</summary>
    /// <seealso cref="CardType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The card brand or network. Typically used in the response.</summary>
    /// <seealso cref="CardRequestBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The billing address for this card. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties.</summary>
    [JsonProperty("billing_address")]
    public AddressPortable? BillingAddress { get; set; }

    /// <summary>Additional attributes associated with the use of this card.</summary>
    [JsonProperty("attributes")]
    public CardAttributes? Attributes { get; set; }

    /// <summary>The PayPal-generated ID for the saved card payment source. Typically stored on the merchant's server.</summary>
    [JsonProperty("vault_id")]
    public string? VaultId { get; set; }

    /// <summary>The PayPal-generated, short-lived, one-time-use token, used to communicate payment information to PayPal for transaction processing.</summary>
    [JsonProperty("single_use_token")]
    public string? SingleUseToken { get; set; }

    /// <summary>Provides additional details to process a payment using a <c>card</c> that has been stored or is intended to be stored (also referred to as stored_credential or card-on-file). Parameter compatibility: <c>payment_type=ONE_TIME</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>usage=FIRST</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>previous_transaction_reference</c> or <c>previous_network_transaction_reference</c> is compatible only with <c>payment_initiator=MERCHANT</c>. Only one of the parameters - <c>previous_transaction_reference</c> and <c>previous_network_transaction_reference</c> - can be present in the request.</summary>
    [JsonProperty("stored_credential")]
    public CardStoredCredential? StoredCredential { get; set; }

    /// <summary>A 3rd party network token refers to a network token that the merchant provisions from and vaults with an external TSP (Token Service Provider) other than PayPal.</summary>
    [JsonProperty("network_token")]
    public NetworkTokenRequest? NetworkToken { get; set; }

    /// <summary>Customizes the payer experience during the 3DS Approval for payment.</summary>
    [JsonProperty("experience_context")]
    public CardExperienceContext? ExperienceContext { get; set; }
}
